using System;
using System.Text;
using System.Runtime.CompilerServices;

// More optimized for speed version
/*
Improvements:
1. Avoid Regex: Replaced regex validation with a simple loop for faster input validation.
2. Avoid repeatedly checking phonePad.ContainsKey(...)
3. Avoid re-creating Dictionary on every call: Used a static array for key mappings.
4. Use switch instead of dictionary lookup for slightly faster access
5️. Inline letter extraction logic (remove repeated code)
*/
public static class Program
{
    public static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Enter input for OldPhonePad function:");
            string input = Console.ReadLine();
            string output = OldPhonePad(input);
            Console.WriteLine($"Output: {output}");
        }
    }

    private static readonly string[] Keypad = new string[10]
    {
        " ",   // 0 → space
        "",    // 1 → (unused)
        "ABC", // 2
        "DEF", // 3
        "GHI", // 4
        "JKL", // 5
        "MNO", // 6
        "PQRS",// 7
        "TUV", // 8
        "WXYZ" // 9
    };

    public static string OldPhonePad(string input)
    {
        if (input == null)
            return string.Empty;

        // fast validation without regex
        int hashCount = 0;
        for (int i = 0; i < input.Length; i++)
        {
            char ch = input[i];
            if (!((ch >= '0' && ch <= '9') || ch == ' ' || ch == '*' || ch == '#'))
                return "invalid input";

            if (ch == '#')
                hashCount++;
        }

        if (hashCount != 1 || input[^1] != '#')
            return string.Empty;

        var result = new StringBuilder();
        char currentChar = '\0';
        int count = 0;

        foreach (char c in input)
        {
            if (c == '#') break;

            if (c == '*')
            {
                if (result.Length > 0)
                    result.Length--;

                currentChar = '\0';
                count = 0;
                continue;
            }

            if (c == ' ')
            {
                AppendLetter(result, currentChar, count);
                currentChar = '\0';
                count = 0;
                continue;
            }

            // numeric key
            if (c == currentChar)
            {
                count++;
            }
            else
            {
                AppendLetter(result, currentChar, count);
                currentChar = c;
                count = 1;
            }
        }

        AppendLetter(result, currentChar, count);
        return result.ToString();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void AppendLetter(StringBuilder sb, char key, int count)
    {
        if (count == 0) return;

        int index = key - '0';
        string letters = Keypad[index];

        if (letters.Length == 0) return; // handles '1'
        sb.Append(letters[(count - 1) % letters.Length]);
    }
}
