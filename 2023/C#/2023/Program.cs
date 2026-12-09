//=============
// Namespaces
//=============
using System;
using System.IO;

//=============
// Aliases
//=============
using Con = System.Console;

namespace ConsoleApp1
{
    internal class Program
    {
        //=============
        // Fields - Private
        //=============
        private string Input_File = @"C:\Code\Training\Advent_Of_Code\2023\Day 1.1 Input Test2.txt";

        //=============
        // Methods - Private
        //=============
        private void Setup_Environment()
        /*
        ===============================================================================================
        PURPOSE:
        -----------------------------------------------------------------------------------------------
        OUTPUT:
        - Output summary 1
        -----------------------------------------------------------------------------------------------
        NOTES:
        - Note 1
        ===============================================================================================
        */
        {
            //=============
            // Setup Environment
            //=============
            Con.WriteLine("Advent of Code 2023, Day 1 - Problem 1 (C#)");

            //=============
            // Body
            //=============
            // Check if the input file exists
            if (!File.Exists(Input_File))
            {
                Con.WriteLine($"Input file not found: {Input_File}");
            }

            //=============
            // Cleanup Environment
            //=============
            return;
        } // private void Setup_Environment()

        static void Main(/*string[] args*/)
        /*
        ===============================================================================================
        PURPOSE:
        -----------------------------------------------------------------------------------------------
        OUTPUT:
        - Output summary 1
        -----------------------------------------------------------------------------------------------
        NOTES:
        - Note 1
        ===============================================================================================
        */
        {
            //=============
            // Variables - Standard
            //=============
            Program My_Program = new();

            //=============
            // Setup Environment
            //=============
            My_Program.Setup_Environment();

            //=============
            // Main
            //=============

            //=============
            // Cleanup Environment
            //=============

            Con.ReadLine();
        } // static void Main(string[] args)
    } // internal class Program
} // namespace ConsoleApp1