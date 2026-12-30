using Azure_LibraryManagement.Services;

namespace Azure_LibraryManagement.Tests;

public class LibraryRulesTests
{
    [Fact]
    public void TraDungHan_KhongBiPhat()
    {
        var fee = LibraryRules.CalculateLateFee(new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 10));
        Assert.Equal(0m, fee);
    }

    [Fact]
    public void TraSom_KhongBiPhat()
    {
        var fee = LibraryRules.CalculateLateFee(new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 8));
        Assert.Equal(0m, fee);
    }

    [Fact]
    public void TraTre3Ngay_Phat15000()
    {
        var fee = LibraryRules.CalculateLateFee(new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 13));
        Assert.Equal(15000m, fee);   // 3 ngày × 5.000 đ
    }

    [Theory]
    [InlineData(2026, true)]
    [InlineData(1450, true)]
    [InlineData(1449, false)]
    [InlineData(2027, false)]
    public void KiemTraNamXuatBan(int year, bool expected)
    {
        Assert.Equal(expected, LibraryRules.IsValidPublishYear(year, currentYear: 2026));
    }
}
