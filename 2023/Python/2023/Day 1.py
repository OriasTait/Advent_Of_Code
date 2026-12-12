# Day 1 Problem 1: Sum of Two Numbers

#=============
# Imports
#
# NOTES:
# - Imports are expected to be loaded at the beginning of the file and remain in memory for the
#   duration of the program.
#=============
from enum import Enum
from numbers import Number
from pathlib import Path
import re  # Regular Expressions
from xml.dom.minidom import CharacterData

#=============
# Enumerations
#=============
class Process_State(Enum):
	'''
	Enumeration for process status

	Attributes:
	  GOOD:  Indicates that the process is good
	  ERROR: Indicates that there is an error in the process
	'''
	GOOD = 0
	ERROR = 1

#=============
# Dictionaries
#=============
Number_Words = {
    "zero": "0",
    "one": "1",
    "two": "2",
    "three": "3",
    "four": "4",
    "five": "5",
    "six": "6",
    "seven": "7",
    "eight": "8",
    "nine": "9"
}

#=============
# Variables - Global
#=============
Current_State = Process_State.GOOD

#Input_File_Name = r"Day 1.1 Input Test.txt" # 142
#Input_File_Name = r"Day 1.2 Input Test.txt" # 281
Input_File_Name = r"Day 1 Input.txt" # 55123/55260

# Define the location of the input file using a relative path based on the source code file location.
# Input_File = Path("..", "..", "Data Files", "Day 1 Input.txt").resolve()

# Create a regular expression from the dictionary keys
# Reference: https://www.w3schools.com/python/python_regex.asp
Number_Words_Pattern = re.compile("|".join(Number_Words.keys()))

Process_Error_Message = ""
Results = 0

#=============
# Functions - Internal
#=============
def _Process_Input_File() -> int:
	'''
	Process the input file and return the results

	Returns:
	  int: The total sum of the two-digit numbers extracted from the input file

	Notes:
	  - The underscore at the beginning of the function name indicates that this function is intended
		for internal use only and should not be called directly from outside the module.
	'''
	# Variables - Global
	global Input_File
	global Current_State
	global Process_Error_Message

	# Variables - Local
	Numbers_In_String = ""
	Total_Sum = 0

	#=============
	# Body
	#=============
	# Open the input file, Read line by line, then close the file.
	with open(Input_File, "r") as file:
		lines = file.read().splitlines()

	# For each line in memory, print the line to the console
	for line in lines:
		# Check if the line is not empty
		if line.strip():
			# Obtain the numbers from the string
			Numbers_In_String = _Replace_Number_Words(line)
			Numbers_In_String = ''.join(Character for Character in Numbers_In_String if Character.isdecimal())

			# Calculate the two-digit number based on the length of the extracted numbers
			# If the length is 0, set it to "00"
			if len(Numbers_In_String) == 0:
				Numbers_In_String = "00"

			# If the length is 1, duplicate the digit to form a two-digit number
			elif len(Numbers_In_String) == 1:
				Numbers_In_String *= 2

			# If the length is greater than 2, take the first and last digit to form a two-digit number
			else:
				Numbers_In_String = Numbers_In_String[0] + Numbers_In_String[-1]

			# Add the two-digit number to the total sum
			Total_Sum += int(Numbers_In_String)

	#=============
	# Cleanup Environment
	#=============
	return Total_Sum

def _Replace_Number_Words(Input_String: str) -> str:
	'''
	Extract digits from the input string, converting number words to digits while supporting
	overlapping words (for example: "twone" => "21").

	Parameters:
	  Input_String (str): The input string to process

	Returns:
	  str: The processed string with number words replaced by digits

	Notes:
	  - The underscore at the beginning of the function name indicates that this function is intended
	    for internal use only and should not be called directly from outside the module.
	'''
	# Variables - Local
	Results = []

	# Parse the input string character by character
	for Index in range(len(Input_String)):
		if Input_String[Index].isdigit():
			Results.append(Input_String[Index])
			continue
		
		# Check for number words in the input string
		for Word, Digit in Number_Words.items():
			if Input_String.startswith(Word, Index):
				Results.append(Digit)
				break

	return ''.join(Results)

def _Setup_Environment():
	'''
	Setup the environment for the solution

	Notes:
	  - The underscore at the beginning of the function name indicates that this function is intended
	    for internal use only and should not be called directly from outside the module.
	'''
	# Variables - Global
	global Input_File
	global Input_File_Name
	global Current_State
	global Process_Error_Message

	#=============
	# Setup Environment
	#=============
	# Present the program header
	print("Advent of Code 2023, Day 1 - Problem 1 (Python)\n")

	# Define the location of the input file using a relative path based on the source code file location.
	Source_Directory = Path(__file__).resolve().parent.parent  # Where the source code file is located
	Year_Directory = Source_Directory.parent  # Where the year directory is located
	Data_Directory = Year_Directory / "Data Files"  # Where the data files are located
	Input_File = Data_Directory / Input_File_Name  # Where the input file is located

	#=============
	# Body
	#=============
	# Check if the input file exists
	if not Path(Input_File).exists():
		Process_Error_Message = f"Input file not found: {Input_File}"
		Current_State = Process_State.ERROR
	
	# Check if the input file is empty
	elif Path(Input_File).stat().st_size == 0:
		Process_Error_Message = f"Input file is empty: {Input_File}"
		Current_State = Process_State.ERROR

#=============
# Body
#=============
# Main
#
# NOTES:
# - The main function is the entry point of the program. It is executed when the script is run directly.
# - Visual Studio Automatically provides the Pause command at the end of the program, so it is not necessary to include it in the code.

if __name__ == "__main__":
	# Setup the environment for the solution
	_Setup_Environment()

	# Process the input file
	if Current_State == Process_State.GOOD:
		# Call the function to process the input file
		Results = _Process_Input_File()

	# Cleanup the environment for the solution
	if Current_State == Process_State.GOOD:
		# Call the function to cleanup the environment
		print(f"The final result is: {Results}\n")
	else:
		# Call the function to cleanup the environment
		print(f"Error: {Process_Error_Message}\n")
