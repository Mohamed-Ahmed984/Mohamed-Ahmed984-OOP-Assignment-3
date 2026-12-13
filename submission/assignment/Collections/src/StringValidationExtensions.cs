using System.Text.RegularExpressions;

public static class StringValidationExtensions
{
    public static bool IsValidEgyptianPhone(this string? value) =>
        value != null && Regex.IsMatch(value, @"\A(?:0|\+20)1[0125][0-9]{8}\z");

    public static bool IsValidEgyptianNationalId(this string? value) =>
        value != null && Regex.IsMatch(value, @"\A[23][0-9]{13}\z");
}
