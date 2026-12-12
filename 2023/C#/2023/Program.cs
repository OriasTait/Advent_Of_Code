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
    internal class Program
    {
        //=============
        // Enumerations
        //=============
        enum Process_State
        {
            Good,
            Error
        }

        //=============
        // Fields - Private
        //=============
        //private readonly string Input_File = @"C:\Code\Training\Advent_Of_Code\2023\Day 1.1 Input Test.txt";  // 142
        private readonly string Input_File = @"C:\Code\Training\Advent_Of_Code\2023\Day 1.2 Input Test.txt";  // 281
        //private readonly string Input_File = @"C:\Code\Training\Advent_Of_Code\2023\Day 1.1 Input.txt"; // 55123
        private Process_State Current_State = Process_State.Good;
        private string Process_Error_Message = string.Empty;

        // Dictionary of number words to their corresponding digits
        private static readonly (string Word, char Digit)[] NumberWords =
            [("zero", '0'), ("one", '1'), ("two", '2'), ("three", '3'), ("four", '4'),
             ("five", '5'), ("six", '6'), ("seven", '7'), ("eight", '8'), ("nine", '9')];

        //=============
        // Methods - Private
        //=============
#pragma warning disable CA1822 // Mark members as static
        private void Pause()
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
            Con.ReadKey();
        } // private void Pause()

        private int Process_Input_File()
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
                    string Numbers_In_String = new([.. converted_line.Where(char.IsDigit)]);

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
        Replace number words in the input string with their corresponding digits. This method is useful
        for converting textual representations of numbers into numeric form.
        -----------------------------------------------------------------------------------------------
        PARAMETERS:
        - input: The input string containing number words to be replaced with digits.
        -----------------------------------------------------------------------------------------------
        OUTPUT:
        - A string with number words replaced by their corresponding digits.
        -----------------------------------------------------------------------------------------------
        NOTES:
        - The method processes the input string in order, ensuring that longer words are matched before
          shorter ones to avoid partial replacements.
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
            for (int i = 0; i < input.Length;)
            {
                // Start with the assumption that no match has been found
                bool matched = false;

                // Check each number word at the current index in the input string
                foreach (var (word, digit) in NumberWords)
                {
                    // Check if the word can fit in the remaining part of the input string
                    if (i + word.Length <= input.Length &&
                        input.AsSpan(i, word.Length).Equals(word, StringComparison.Ordinal))
                    {
                        Results.Append(digit);
                        i += word.Length;   // increment the index by the length of the matched word
                        matched = true;
                        break;
                    }
                }

                // If no match was found, append the current character and move to the next one
                if (!matched)
                {
                    Results.Append(input[i]);
                    i++;
                }
            }

            //=============
            // Cleanup Environment
            //=============
            return Results.ToString();
        } // private static string Replace_Number_Words(string input)

        private void Setup_Environment()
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
        } // private void Setup_Environment()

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
            Program My_Program = new();
            int Results = 0;

            //=============
            // Setup Environment
            //=============
            My_Program.Setup_Environment();

            //=============
            // Main
            //=============
            if (My_Program.Current_State == Process_State.Good)
            {
                Results = My_Program.Process_Input_File();
            }

            //=============
            // Cleanup Environment
            //=============
            // Return the Results to the user
            if (My_Program.Current_State == Process_State.Error)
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