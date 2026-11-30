using Collections;

Console.WriteLine("=== Egyptian Phone Validation ===");
Console.WriteLine($"\"01012345678\"   -> {"01012345678".IsValidEgyptianPhone()} (expected: True)");
Console.WriteLine($"\"+201512345678\" -> {"+201512345678".IsValidEgyptianPhone()} (expected: True)");
Console.WriteLine($"\"01312345678\"   -> {"01312345678".IsValidEgyptianPhone()} (expected: False)");
Console.WriteLine($"\"0101234567\"    -> {"0101234567".IsValidEgyptianPhone()} (expected: False)");
Console.WriteLine($"\"0101234567a\"   -> {"0101234567a".IsValidEgyptianPhone()} (expected: False)");
Console.WriteLine($"null            -> {((string?)null).IsValidEgyptianPhone()} (expected: False)");
Console.WriteLine($"\"\"              -> {"".IsValidEgyptianPhone()} (expected: False)");
Console.WriteLine($"\"   \"           -> {"   ".IsValidEgyptianPhone()} (expected: False)");

Console.WriteLine();
Console.WriteLine("=== Egyptian National ID Validation ===");
Console.WriteLine($"\"29901011234567\" -> {"29901011234567".IsValidEgyptianNationalId()} (expected: True)");
Console.WriteLine($"\"19901011234567\" -> {"19901011234567".IsValidEgyptianNationalId()} (expected: False)");
Console.WriteLine($"\"2990101123456\"  -> {"2990101123456".IsValidEgyptianNationalId()} (expected: False)");
Console.WriteLine($"null             -> {((string?)null).IsValidEgyptianNationalId()} (expected: False)");
Console.WriteLine($"\"\"               -> {"".IsValidEgyptianNationalId()} (expected: False)");
Console.WriteLine($"\"   \"            -> {"   ".IsValidEgyptianNationalId()} (expected: False)");
