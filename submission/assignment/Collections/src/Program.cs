string[] phones = ["01012345678", "+201512345678", "01312345678", "0101234567", "0101234567a"];
foreach (var phone in phones)
    Console.WriteLine($"{phone} => {phone.IsValidEgyptianPhone()}");

string[] ids = ["29901011234567", "19901011234567", "2990101123456"];
foreach (var id in ids)
    Console.WriteLine($"{id} => {id.IsValidEgyptianNationalId()}");
