using System.Globalization;

namespace MovieSeatBookingMVC.Extensions;

public static class BookingExtensions
{
    public static string ToSeatCode(this int rowIndex, int colIndex) => $"{(char)('A' + rowIndex)}{colIndex + 1}";
    public static string ToInrFormat(this decimal amount) => amount.ToString("₹#,##0.00", CultureInfo.GetCultureInfo("en-IN"));
}
