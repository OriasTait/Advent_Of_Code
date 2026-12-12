//=============
// Namespaces
//=============
using System;
using System.IO;
using System.Linq;
using System.Text;

//=============
// Aliases
//=============
using Con = System.Console;

namespace ConsoleApp1
{
    public class Day_1
    {
        //=============
        // Enumerations
        //=============
        public enum Process_State
        {
            Good,
            Error
        }

        //=============
        // Fields - Private
        //=============
        //private readonly string File_Name = @"Day 1.1 Input Test.txt";  // 142
        //private readonly string File_Name = @"Day 1.2 Input Test.txt";  // 281
        public readonly string File_Name = @"Day 1 Input.txt"; // 55123/55260
        public string Input_File = string.Empty; // 55123/55260
        public Process_State Current_State = Process_State.Good;
        public string Process_Error_Message = string.Empty;

        // Dictionary of number words to their corresponding digits
        public static readonly (string Word, char Digit)[] Number_Words =
            [("zero", '0'), ("one", '1'), ("two", '2'), ("three", '3'), ("four", '4'),
             ("five", '5'), ("six", '6'), ("seven", '7'), ("eight", '8'), ("nine", '9')];

        //=============
        // Methods - Private
        //=============
#pragma warning disable CA1822 // Mark members as static
        public void Pause()
#pragma warning restore CA1822 // Mark members as static
        /*
        ===============================================================================================
        PURPOSE:
        Pause the program execution until the user presses a key. This method is useful for allowing
        the user to see the program output before moving on.
        -----------------------------------------------------------------------------------------------
        NOTES:
        - Any key press will resume the program execution.
        ===============================================================================================
        */
        {
            //=============
            // Body
            //=============
            Con.WriteLine("Press any key to continue...");
            Con.ReadLine();
        } // public void Pause()

        public int Process_Input_File()
        /*
        ===============================================================================================
        PURPOSE:
        This method reads an input file line by line, extracts integers from each line, processes them
        to form two-digit numbers, and calculates the total sum of these two-digit numbers. The result
        is then output to the console.
        -----------------------------------------------------------------------------------------------
        OUTPUT:
        - The sum of all two-digit numbers extracted from the input file is printed to the console.
        -----------------------------------------------------------------------------------------------
        NOTES:
        - The method handles lines with varying numbers of digits, ensuring that the final two-digit
          number is correctly formed based on the specified rules.
        ===============================================================================================
        */
        {
            //=============
            // Variables - Standard
            //=============
            int Total_Sum = 0;

            //=============
            // Body
            //=============
            // Open the input file, Read line by line, then close the file.
            string[] lines = File.ReadAllLines(Input_File);

            // Iterate through each line in the input file
            foreach (string line in lines)
            {
                // Check if the line is not empty
                if (!string.IsNullOrWhiteSpace(line))
                {
                    // Update the line to replace the spelling of numbers with their corresponding digits
                    string converted_line = Replace_Number_Words(line);

                    // Use LINQ to extract the integers from the string
#pragma warning disable IDE0090 // Use 'new(...)'
#pragma warning disable IDE0305 // Simplify collection initialization
                    string Numbers_In_String = new string(converted_line.Where(char.IsDigit).ToArray());
#pragma warning restore IDE0305 // Simplify collection initialization
#pragma warning restore IDE0090 // Use 'new(...)'

                    // Get the length of the extracted numbers
                    int Length = Numbers_In_String.Length;

                    // Calculate the two-digit number based on the length of the extracted numbers
                    switch (Length)
                    {
                        case 0:
                            Numbers_In_String = "00";
                            break;
                        case 1:
                            Numbers_In_String = $"{Numbers_In_String}{Numbers_In_String}";
                            break;
                        case 2:
                            // Do nothing, keep the two digits as they are
                            break;
                        default:
                            // Indexing starts at 0, so we take the first and last character to form a two-digit number
                            Numbers_In_String = $"{Numbers_In_String[0]}{Numbers_In_String[Length - 1]}";
                            break;
                    }

                    // Add the two-digit number to the total sum
                    Total_Sum += int.Parse(Numbers_In_String);
                }
            } //  foreach (string line in lines)

            //=============
            // Cleanup Environment
            //=============
            // Output the result
            return Total_Sum;
        } // private int Process_Input_File()

        private static string Replace_Number_Words(string input)
        /*
        ===============================================================================================
        PURPOSE:
        Extract digits from the input string, converting number words to digits while supporting
        overlapping words (for example: "twone" => "21").
        -----------------------------------------------------------------------------------------------
        PARAMETERS:
        - input: The input string containing number words and/or numeric digits.
        -----------------------------------------------------------------------------------------------
        OUTPUT:
        - A string that contains only the digits discovered in the input.
        ===============================================================================================
        */
        {
            //=============
            // Variables - Standard
            //=============
            var Results = new StringBuilder();

            //=============
            // Body
            //=============
            for (int i = 0; i < input.Length; i++)
            {
                // If the current character is a digit, append it to the results and continue to the next character
                if (char.IsDigit(input[i]))
                {
                    Results.Append(input[i]);
                    continue;
                }

                // Check for number words in the input string
                foreach (var (word, digit) in Number_Words)
                {
                    if (i + word.Length <= input.Length &&
                        input.AsSpan(i, word.Length).Equals(word, StringComparison.Ordinal))
                    {
                        Results.Append(digit);
                        break;
                    }
                }
            }

            //=============
            // Cleanup Environment
            //=============
            return Results.ToString();
        } // private static string Replace_Number_Words(string input)

        public void Setup_Environment()
        /*
        ===============================================================================================
        PURPOSE:
        This method sets up the environment for the program execution. It checks for the existence and
        validity of the input file, and presents the program header to the user. If the input file is
        not found or is empty, it sets the current state to Error.
        -----------------------------------------------------------------------------------------------
        OUTPUT:
        - The program header is printed to the console.
        -----------------------------------------------------------------------------------------------
        NOTES:
        - This method checks for the existence and validity of the input file.
        ===============================================================================================
        */
        {
            //=============
            // Setup Environment
            //=============
            // Present the program header
            Con.WriteLine("Advent of Code 2023, Day 1 - Problem 1 (C#)\n");

            //=============
            // Body
            //=============
            // Define the location of the input file using a relative path based on the source code file location.
            DirectoryInfo? directory = new(AppContext.BaseDirectory);

            for (int i = 0; i < 5 && directory is not null; i++)
                directory = directory.Parent;

            if (directory is null)
                throw new DirectoryNotFoundException("Could not locate the data directory.");

            Input_File = Path.Combine(
                directory.FullName,
                "Data Files",
                File_Name);

            // Check if the input file exists
            if (!File.Exists(Input_File))
            {
                Process_Error_Message = $"Input file not found: {Input_File}";
                Current_State = Process_State.Error;
            }

            // Check if the input file is empty
            else if (new FileInfo(Input_File).Length == 0)
            {
                Process_Error_Message = $"Input file is empty: {Input_File}";
                Current_State = Process_State.Error;
            }
        } // public void Setup_Environment()

    } // public class Day_1

    public class Program
    {
        static void Main(/*string[] args*/)
        /*
        ===============================================================================================
        PURPOSE:
        This is the main entry point of the program. It initializes the program, sets up the environment,
        processes the input file if the environment is set up correctly, and finally pauses for user
        input before exiting.
        -----------------------------------------------------------------------------------------------
        OUTPUT:
        - The program outputs the sum of all two-digit numbers extracted from the input file to the
          console.
        ===============================================================================================
        */
        {
            //=============
            // Variables - Standard
            //=============
            Day_1 My_Program = new();
            int Results = 0;

            //=============
            // Setup Environment
            //=============
            My_Program.Setup_Environment();

            //=============
            // Main
            //=============
            if (My_Program.Current_State == Day_1.Process_State.Good)
            {
                Results = My_Program.Process_Input_File();
            }

            //=============
            // Cleanup Environment
            //=============
            // Return the Results to the user
            if (My_Program.Current_State == Day_1.Process_State.Error)
            {
                Con.WriteLine($"Error: {My_Program.Process_Error_Message}\n");
            }
            else
            {
                Con.WriteLine($"The final result is: {Results}\n");
            }
            My_Program.Pause();
        } // static void Main(string[] args)
    } // internal class Program
} // namespace ConsoleApp1