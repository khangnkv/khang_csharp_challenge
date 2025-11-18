# Old Phone Pad Coding Challenge

This project implements the logic for decoding text input from an old-style phone keypad, as described in the coding challenge. It is a C# console application targeting .NET 10.0.
### 🤖 AI Assistance Disclosure
AI was used to assist with parts of this project. See the prompt and conversation here:
[AI Prompt Log](./prompt.md)

## Problem Description

Given a string representing key presses on a classic phone keypad, the program outputs the corresponding text. The mapping and rules are as follows:

### Keypad Mapping
- 2: A, B, C
- 3: D, E, F
- 4: G, H, I
- 5: J, K, L
- 6: M, N, O
- 7: P, Q, R, S
- 8: T, U, V
- 9: W, X, Y, Z
- 0: (space)

### Input Rules
1. Pressing a number multiple times cycles through its letters (e.g., '2' once = 'A', twice = 'B').
2. A space (' ') indicates a pause, starting a new letter.
3. '*' deletes the last character entered.
4. Changing the number also starts a new letter.
5. Input cannot contain non-numeric characters except space, '*', and '#'. '#' must appear only at the end.
6. All output is capitalized.

### Example Inputs
| Input                        | Output      |
|------------------------------|-------------|
| 33#                          | E           |
| 227*#                        | B           |
| 4433555 555666#              | HELLO       |
| 8 88777444666*664#           | TURING      |
| 2222#                        | A           |
| 222a#                        | invalid input|
| 4433555 5556660 96667775553# | HELLO WORLD |

## Usage

### Run the Application
1. Build the project using your preferred .NET build tool.
2. Run the executable. The program will prompt for input repeatedly until you exit (Ctrl+C).

```
Enter input for OldPhonePad function:
4433555 555666#
Output: HELLO
```

### Function
- `OldPhonePad(string input)`: Returns the decoded string or an error/empty string for invalid input.

## Test Cases

- `OldPhonePad("33#")` → `E`
- `OldPhonePad("227*#")` → `B`
- `OldPhonePad("4433555 555666#")` → `HELLO`
- `OldPhonePad("8 88777444666*664#")` → `TURING`
- `OldPhonePad(null)` → `""` (empty string)
- `OldPhonePad("2222#")` → `A` (wraps around)
- `OldPhonePad("222a#")` → `invalid input`
- `OldPhonePad("4433555 5556660 96667775553#")` → `HELLO WORLD`

## Project Structure
- [`Program_ver2.cs`](./ConsoleApp1/Program_ver2.cs): Main logic and entry point.
- [`ConsoleApp1.csproj`](./ConsoleApp1/ConsoleApp1.csproj): Project file.

## Requirements
- .NET 10.0 SDK or later

## License
This project is for educational purposes.
