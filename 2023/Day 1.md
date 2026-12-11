# Day 1 Problem 1: Sum of Two Numbers
Day 1 of the 2023 Advent of Code challenge: [Advent Of Code 2023](https://adventofcode.com/2023)

## Problem Description
The newly-improved calibration document consists of lines of text; each line originally contained a specific calibration value that
the Elves now need to recover. On each line, the calibration value can be found by combining the first digit and the last digit (in
that order) to form a single two-digit number.

For example:

1abc2
pqr3stu8vwx
a1b2c3d4e5f
treb7uchet

In this example, the calibration values of these four lines are 12, 38, 15, and 77. Adding these together produces 142.

Consider your entire calibration document. What is the sum of all of the calibration values?

## Problem 1 Pseudocode
### Analysis
The input document has 1,000 lines.  Each line is calculated into a two-digit number having a maximum value of 99.
Therefore, the maximum value of the sum of all two-digit numbers is 99,000.

The following assumptions will be made for this solution:
- The machine running the solution has sufficient memory to store the original input line and the two-digit number derived from it.
- Blank lines in the input document will be ignored.

### Outline/Pseudocode
BEGIN
  Input_File = Day 1.1 Input.txt
  Memory_Storage = [<Original_Line>, <Two_Digit_Number>]
  Sum_Storage = 0

  Open, read the file into memory, close the file

  BEGIN
    Read the line.

    Store the original line in Memory_Storage with a placeholder for the two-digit number.

    Obtain the two-digit number from the original line.
      Identify the first digit in the line.
        Store the original line in an array
        Start at the left of the array and move right until a digit is found.
        Store the array index and the first digit in variables

      Identify the last digit in the line.
        Start at the right of the array and move left until a digit is found.
        Store the array index and the last digit in variables
        If the index of the first digit is the same as the index, duplicate the first digit and store it as the last digit.

      Combine the first and last digit to form a two-digit number.

      Return the two-digit number to the calling function.

    Update the two-digit number in Memory_Storage for the original line.

    Add the two-digit number to Sum_Storage.
  END
	
  Close Input_File

  Return the value of Sum_Storage
END
