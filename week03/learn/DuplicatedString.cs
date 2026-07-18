public class DuplicatedString
{
    public static void Run()
    {
        var duplicatedChecker = new DuplicatedString();
        Console.WriteLine(duplicatedChecker.CheckString("abcddef"));
        Console.WriteLine(duplicatedChecker.CheckString("aaaaaaaaaa"));
        Console.WriteLine(duplicatedChecker.CheckString("abB"));
        Console.WriteLine(duplicatedChecker.CheckString("ab2(:~"));
        Console.WriteLine(duplicatedChecker.CheckString("abcab);ad.cca"));
    }

private string CheckString(string fromString)
    {
        Dictionary<char, int> duplicatedChars = new();
        foreach (char c in fromString)
        {
            if (duplicatedChars.ContainsKey(c))
            {
                duplicatedChars[c]++;
            }
            else
            {
                duplicatedChars[c] = 0;
            }
        }

        string duplicatedAnswer = "";
        foreach (var (key, value) in duplicatedChars)
        {
            duplicatedAnswer += $"{key} - duplicated {value} time(s)\n";
        };

        return duplicatedAnswer;
    }
}