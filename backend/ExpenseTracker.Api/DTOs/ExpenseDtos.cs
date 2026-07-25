namespace ExpenseTracker.Api.DTOs;

public record ExpenseCreateDto(string Description, decimal Amount, DateTime Date, int CategoryId);

public record ExpenseUpdateDto(string Description, decimal Amount, DateTime Date, int CategoryId);

public record ExpenseResponseDto(int Id, string Description, decimal Amount, DateTime Date, int CategoryId, string CategoryName);

public record CategoryDto(int Id, string Name);

public record CategorySummaryDto(int CategoryId, string CategoryName, decimal Total, int Count);

public record MonthlySummaryDto(int Year, int Month, decimal Total);
