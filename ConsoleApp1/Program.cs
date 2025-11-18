// Maps multi-tap phone keypad input to text.
// Conditions based on old mobile keypad rules:
//
// 1. Pressing a number cycles through letters on that key
//    (2 → A, 22 → B, 222 → C, 2222 → A again).
// 2. Space (' ') represents a 1-second pause → confirms previous letter.
// 3. '*' deletes the last confirmed character.
// 4. '#' marks the end of input (must be the final character).
// 5. Only digits, space, '*', and '#' are allowed.
// 6. Output is returned in UPPERCASE.
//
public static class Program {
    // Uncomment the Main method for local testing
    // 1st version
    //     public static void Main(string[] args)
    // {
    //     // Example usage or leave empty if only for testing
    //     Console.WriteLine(OldPhonePad("8 88777444666*664#")); // Output: TURING
    //     Console.WriteLine(OldPhonePad("33#")); // Output: E
    //     Console.WriteLine(OldPhonePad("227*#")); // Output: B
    //     Console.WriteLine(OldPhonePad("4433555 555666#")); // Output: HELLO
    // }
    
    // 2nd version for user input terminal, loop until ctrl+C to exit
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
	public static string OldPhonePad(string input) {
		// == Input Validation ==

        // Null returns empty result
		if (input == null) {return string.Empty;}
        // Reject invalid characters (anything not 0-9, space, *, or #)
        if (System.Text.RegularExpressions.Regex.IsMatch(input, @"[^0-9 *#]")){return "invalid input";}

        // Input must contain exactly one '#' and it must be the last character
        if(input.Count(c => c == '#') != 1 || input[^1] != '#'){return string.Empty;}


        // == Keypad Character Mapping ==
        // Dictionary ensures O(1) letter lookup.
        var phonePad = new Dictionary<char, string>
        {
            {'2', "ABC"},
            {'3', "DEF"},
            {'4', "GHI"},
            {'5', "JKL"},
            {'6', "MNO"},
            {'7', "PQRS"},
            {'8', "TUV"},
            {'9', "WXYZ"},
            {'0', " "} // zero produces a space
        };

        var result = new System.Text.StringBuilder();
        var currentChar = '\0'; // Tracks which key is being pressed repeatedly
        var count = 0;          // Number of times the key is pressed
        foreach (var c in input)
        {
            if (c == '#')
            {
                // End of input
                break;
            }
            else if (c == '*')
            {
                // "*" Delete last character
                if (result.Length > 0)
                {
                    result.Length--;
                }
                currentChar = '\0';
                count = 0;
            }

            // Space confirms previous character (pause between letters)
            else if (c == ' ')
            {
                // Pause, finalize current character
                if (currentChar != '\0' && phonePad.ContainsKey(currentChar))
                {
                    var letters = phonePad[currentChar];
                    var index = (count - 1) % letters.Length;
                    result.Append(letters[index]);
                }
                currentChar = '\0';
                count = 0;
            }
            else
            {
                // Handle numeric key press
                if (c == currentChar)
                {
                    // Still pressing same key → cycle letter
                    count++;
                }
                else
                {
                    // Finalize previous key before switching to a new key
                    if (currentChar != '\0' && phonePad.ContainsKey(currentChar))
                    {
                        var letters = phonePad[currentChar];
                        var index = (count - 1) % letters.Length;
                        result.Append(letters[index]);
                    }
                    currentChar = c;
                    count = 1;
                }
            }
        }
        
        // Finalize last letter if applicable
        if (currentChar != '\0' && phonePad.ContainsKey(currentChar))
        {
            var letters = phonePad[currentChar];
            var index = (count - 1) % letters.Length;
            result.Append(letters[index]);
        }
        return result.ToString();
	}
    private static void AppendLetter(
        System.Text.StringBuilder result,
        Dictionary<char, string> phonePad,
        char current,
        int count)
    {
        if (current != '\0' && phonePad.ContainsKey(current))
        {
            var letters = phonePad[current];
            var index = (count - 1) % letters.Length;
            result.Append(letters[index]);
        }
    }
}
