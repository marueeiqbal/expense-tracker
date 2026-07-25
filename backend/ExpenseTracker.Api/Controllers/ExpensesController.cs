using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.DTOs;
using ExpenseTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly AppDbContext _db;

    public ExpensesController(AppDbContext db) => _db = db;

    private static ExpenseResponseDto ToDto(Expense e) =>
        new(e.Id, e.Description, e.Amount, e.Date, e.CategoryId, e.Category?.Name ?? "");

    // GET /api/expenses?categoryId=1&from=2026-01-01&to=2026-01-31
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExpenseResponseDto>>> GetAll(
        [FromQuery] int? categoryId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var query = _db.Expenses.Include(e => e.Category).AsQueryable();

        if (categoryId is not null)
            query = query.Where(e => e.CategoryId == categoryId);
        if (from is not null)
            query = query.Where(e => e.Date >= from);
        if (to is not null)
            query = query.Where(e => e.Date <= to);

        var expenses = await query.OrderByDescending(e => e.Date).ToListAsync();
        return Ok(expenses.Select(ToDto));
    }

    // GET /api/expenses/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExpenseResponseDto>> GetById(int id)
    {
        var expense = await _db.Expenses.Include(e => e.Category).FirstOrDefaultAsync(e => e.Id == id);
        if (expense is null) return NotFound();
        return Ok(ToDto(expense));
    }

    // POST /api/expenses
    [HttpPost]
    public async Task<ActionResult<ExpenseResponseDto>> Create(ExpenseCreateDto dto)
    {
        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists) return BadRequest($"Category {dto.CategoryId} does not exist.");

        var expense = new Expense
        {
            Description = dto.Description,
            Amount = dto.Amount,
            Date = dto.Date,
            CategoryId = dto.CategoryId
        };

        _db.Expenses.Add(expense);
        await _db.SaveChangesAsync();
        await _db.Entry(expense).Reference(e => e.Category).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = expense.Id }, ToDto(expense));
    }

    // PUT /api/expenses/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ExpenseUpdateDto dto)
    {
        var expense = await _db.Expenses.FindAsync(id);
        if (expense is null) return NotFound();

        var categoryExists = await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists) return BadRequest($"Category {dto.CategoryId} does not exist.");

        expense.Description = dto.Description;
        expense.Amount = dto.Amount;
        expense.Date = dto.Date;
        expense.CategoryId = dto.CategoryId;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/expenses/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var expense = await _db.Expenses.FindAsync(id);
        if (expense is null) return NotFound();

        _db.Expenses.Remove(expense);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // GET /api/expenses/summary/by-category
    [HttpGet("summary/by-category")]
    public async Task<ActionResult<IEnumerable<CategorySummaryDto>>> SummaryByCategory()
    {
        var grouped = await _db.Expenses
            .GroupBy(e => e.CategoryId)
            .Select(g => new { CategoryId = g.Key, Total = g.Sum(e => e.Amount), Count = g.Count() })
            .ToListAsync();

        var categories = await _db.Categories.ToDictionaryAsync(c => c.Id, c => c.Name);

        var summary = grouped
            .Select(g => new CategorySummaryDto(
                g.CategoryId,
                categories.TryGetValue(g.CategoryId, out var name) ? name : "Unknown",
                g.Total,
                g.Count))
            .OrderByDescending(s => s.Total)
            .ToList();

        return Ok(summary);
    }

    // GET /api/expenses/summary/by-month
    [HttpGet("summary/by-month")]
    public async Task<ActionResult<IEnumerable<MonthlySummaryDto>>> SummaryByMonth()
    {
        var expenses = await _db.Expenses.ToListAsync();

        var summary = expenses
            .GroupBy(e => new { e.Date.Year, e.Date.Month })
            .Select(g => new MonthlySummaryDto(g.Key.Year, g.Key.Month, g.Sum(e => e.Amount)))
            .OrderBy(s => s.Year).ThenBy(s => s.Month)
            .ToList();

        return Ok(summary);
    }
}
