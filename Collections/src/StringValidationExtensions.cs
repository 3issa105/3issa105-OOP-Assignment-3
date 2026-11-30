using System.Text.RegularExpressions;

namespace Collections;

public static class StringValidationExtensions
{
    private static readonly Regex EgyptianPhoneRegex =
        new(@"\A(\+20|0)1[0125][0-9]{8}\z", RegexOptions.Compiled);

    private static readonly Regex EgyptianNationalIdRegex =
        new(@"\A[23][0-9]{13}\z", RegexOptions.Compiled);

    public static bool IsValidEgyptianPhone(this string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return false;

        return EgyptianPhoneRegex.IsMatch(phone);
    }

    public static bool IsValidEgyptianNationalId(this string? nationalId)
    {
        if (string.IsNullOrWhiteSpace(nationalId))
            return false;

        return EgyptianNationalIdRegex.IsMatch(nationalId);
    }
}
