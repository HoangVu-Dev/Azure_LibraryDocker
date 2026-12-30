namespace Azure_LibraryManagement.Services;

// Quy tắc nghiệp vụ thuần (không cần database) để viết Unit Test
public static class LibraryRules
{
    public const decimal LateFeePerDay = 5000m;   // phí trả sách trễ: 5.000 đ / ngày

    // Số ngày trễ hạn; trả đúng hạn hoặc trả sớm = 0
    public static int DaysLate(DateOnly dueDate, DateOnly returnDate)
        => Math.Max(0, returnDate.DayNumber - dueDate.DayNumber);

    // Tiền phạt = số ngày trễ × phí mỗi ngày
    public static decimal CalculateLateFee(DateOnly dueDate, DateOnly returnDate)
        => DaysLate(dueDate, returnDate) * LateFeePerDay;

    // Năm xuất bản hợp lệ: từ 1450 (máy in Gutenberg) đến năm hiện tại
    public static bool IsValidPublishYear(int year, int currentYear)
        => year >= 1450 && year <= currentYear;
}
