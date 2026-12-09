# Day 1 Problem 1: Sum of Two Numbers

#=============
# Imports
#
# NOTES:
# - Imports are expected to be loaded at the beginning of the file and remain in memory for the
#   duration of the program.
#=============
from enum import Enum
from pathlib import Path
from string import digits

#=============
# Enumerations
#=============
class Process_Steps(Enum):
	'''
	Enumeration for process status
	Attributes:
	  GOOD: Indicates that the process is good
	  ERROR: Indicates that there is an error in the process
	'''
	Setup_Environment = 0
	Process_Input_File = 1
	Return_Results = 2

#=============
# Variables - Global
#=============
Input_File = "C:\\Code\\Training\\Advent_Of_Code\\2023\\Day 1.1 Input Test.txt"
Process_Error = ""
Process_Good = True
Process_Step = Process_Steps.Setup_Environment

#=============
# Functions - Internal
#=============
def _File_Exists(File_Name):
	'''
	Check if the given file exists

	Args:
	  File_Name (str): The name of the file to check

	Returns:
	  True if the file exists, False otherwise

	Notes:
	  The underscore at the beginning of the function name indicates that this function is intended
	  for internal use only and should not be called directly from outside the module.
	'''

	# Variables - Global
	global Process_Error

	# Variables - Local
	Results = False
	
	if Path(File_Name).exists():
		Results = True
	else:
		Process_Error = f"Input file does not exist: {File_Name}"

	return Results

def _Process_Input_File(File_Name):
	'''
	Process the input file and calculate the sum of two-digit numbers

	Args:
	  File_Name (str): The name of the input file to process

	Returns:
	  The sum of two-digit numbers in the input file

	Notes:
	  The underscore at the beginning of the function name indicates that this function is intended
	  for internal use only and should not be called directly from outside the module.
	'''

	# Variables - Global
	global Process_Error

	# Variables - Local
	Sum_Storage = 0
	
	try:
		# Open the input file and read each line
		with open(File_Name, 'r') as file:
			# Read each line in the input file
			for line in file:
				# Strip leading and trailing whitespace from the line
				line = line.strip()

				# Check if the line is not blank
				if line:  # Ignore blank lines
					# Extract digits from the line
					digits_in_line = ''.join(c for c in line if c.isdecimal())

					# Check if there are any digits in the line
					if digits_in_line:
						digits_in_line = int(digits_in_line, base=10)
					else:
						digits_in_line = 0
					
					print(f"Line: {line}, Digits: {digits_in_line}")

					# two_digit_number = _Get_Two_Digit_Number(line)
					# Sum_Storage += two_digit_number
	except Exception as e:
		Process_Error = f"Error processing input file: {e}"
	return Sum_Storage

#=============
# Functions - External
#=============
def Setup_Environment():
	'''
	Setup the environment for the solution

	Output:
	  Update the global variable Process_Good to True if the environment is setup correctly,
	  otherwise set it to False.
	'''

	# Variables - Global
	global Process_Good
	global Process_Step

	# Check if the input file exists
	Results = _File_Exists(Input_File)

	# Update the global variable Process_Good to reflect the results of the environment setup
	Process_Good = Results

	# Set the next process step based on the results of the environment setup
	if Process_Good:
		Process_Step = Process_Steps.Process_Input_File

#=============
# Body
#=============
# Main
if __name__ == "__main__":
	print("Advent of Code 2023, Day 1 - Problem 1 (Python)")

	# Setup the environment for the solution
	Setup_Environment()

	# Process the input file and calculate the sum of two-digit numbers
	if Process_Good and Process_Step == Process_Steps.Process_Input_File:
		print("Process the input file")
		# TODO: Implement the logic to process the input file and calculate the sum of two-digit numbers
		_Process_Input_File(Input_File)
	
	# The previous step had an error
	elif Process_Step == Process_Steps.Setup_Environment:
		print(Process_Error)

	# Return the results
	if Process_Good and Process_Step == Process_Steps.Return_Results:
		print("Return the sum of two-digit numbers")
		# TODO: Implement the logic to return the sum of two-digit numbers
	
	# The previous step had an error
	elif Process_Step == Process_Steps.Process_Input_File:
		print(Process_Error)
