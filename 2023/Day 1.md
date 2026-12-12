# Day 1 Problem 1: Sum of Two Numbers
Day 1 Problem 1 of the 2023 Advent of Code challenge: [Advent Of Code 2023](https://adventofcode.com/2023)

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

  Setup the Environment
  - Validate the file exists
  - Validate the file has data

  Process Input File
  - Open, read the file into memory, close the file

  - For each line in memory, do the following:
    - Check if the line is not empty
    - Extract the integers from the string
    - Obtain the length of the extracted numbers
    - Calculate the two-digit number based on the length of the extracted numbers
      - If Length = 0, then the two-digit number is 00
      - If Length = 1, then the two-digit number is the single digit repeated twice
      - If Length = 2, then the two-digit number is the first digit followed by the second digit
      - If Length > 2, then the two-digit number is the first digit followed by the last digit
    - Add the two-digit number to the total sum
  
  - Return the sum of the identified two-digit numbers

# Day 1 Problem 2: Digits as words
Day 1 Problem 2 of the 2023 Advent of Code challenge: [Advent Of Code 2023](https://adventofcode.com/2023)

## Problem Description
Your calculation isn't quite right. It looks like some of the digits are actually spelled out with letters: one, two, three, four,
five, six, seven, eight, and nine also count as valid "digits".

Equipped with this new information, you now need to find the real first and last digit on each line. For example:

two1nine
eightwothree
abcone2threexyz
xtwone3four
4nineeightseven2
zoneight234
7pqrstsixteen

In this example, the calibration values are 29, 83, 13, 24, 42, 14, and 76. Adding these together produces 281.

What is the sum of all of the calibration values?

### Analysis
This uses the same source file as the first problem.

### Outline/Pseudocode
- Create a dictionary of spelled-out digits and their corresponding integer values

Update the processing of the input file to include the following:
- For each line in memory, do the following:
  - Check if the line is not empty
  - Extract the integers and spelled-out digits from the string  <= Modification from Problem 1
    - Update the current line to replace the spelled-out digits with their corresponding integer values
    - Extract the integers from the string
  - Obtain the length of the extracted numbers
  - Calculate the two-digit number based on the length of the extracted numbers
    - If Length = 0, then the two-digit number is 00
    - If Length = 1, then the two-digit number is the single digit repeated twice
    - If Length = 2, then the two-digit number is the first digit followed by the second digit
    - If Length > 2, then the two-digit number is the first digit followed by the last digit
  - Add the two-digit number to the total sum