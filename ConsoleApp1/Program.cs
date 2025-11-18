// C# Coding Challenge Conditions
/*
1. Press 2 once returns "a" and press twice returns "b"
2. pause a second means new letter enter. eg: 222 2 22 returns "cab" where space = 1s wait
3. * for delete latest char, # for enter
4. change number means new letter enter 
5. input can't contain non-numeric chars except space, *, # and # should be at the -1 array, not anywhere else
6. all outputs are capitalized
*/

/* 
example inputs:
OldPhonePad(“33#”) => output: E
OldPhonePad(“227*#”) => output: B
OldPhonePad(“4433555 555666#”) => output: HELLO
OldPhonePad(“8 88777444666*664#”) => output: TURI(O IS DELETED)NG => TURING

extra test cases:
OldPhonePad(null) => output: “” (empty string)
OldPhonePad(“2222#”) => output: A (cycle back to start)
OldPhonePad(“222a#”) => output: “invalid input” (non-numeric char)
OldPhonePad(“4433555 5556660 96667775553#”) => output: “HELLO WORLD” 
*/
// Simple implementation to satisfy test cases, GPT-4.1 from copilot agent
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
		// check if condition 5 met
		if (input == null) {return string.Empty;}
        else if (System.Text.RegularExpressions.Regex.IsMatch(input, @"[^0-9 *#]")){return "invalid input";}
        else if(input.Count(c => c == '#') != 1 || input[^1] != '#'){return string.Empty;}
            //pass through all base requirements, now going to translate to text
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
                {'0', " "}
            };

            var result = new System.Text.StringBuilder();
            var currentChar = '\0';
            var count = 0;
            foreach (var c in input)
            {
                if (c == '#')
                {
                    // End of input
                    break;
                }
                else if (c == '*')
                {
                    // Delete last character
                    if (result.Length > 0)
                    {
                        result.Length--;
                    }
                    currentChar = '\0';
                    count = 0;
                }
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
                    // Number pressed
                    if (c == currentChar)
                    {
                        count++;
                    }
                    else
                    {
                        // Finalize previous character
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
            // Finalize last character if any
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
