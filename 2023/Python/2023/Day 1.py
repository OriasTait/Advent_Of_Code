# Day 1 Problem 1: Sum of Two Numbers

#=============
# Imports
#
# NOTES:
# - Imports are expected to be loaded at the beginning of the file and remain in memory for the
#   duration of the program.
#=============
from pathlib import Path

#=============
# Enumerations
#=============

#=============
# Variables - Global
#=============
Input_File = r"C:\Code\Training\Advent_Of_Code\2023\Day 1.1 Input Test2.txt"

#=============
# Functions - Internal
#=============
def _Setup_Environment():
	'''
	Setup the environment for the solution

	Notes:
	  - The underscore at the beginning of the function name indicates that this function is intended
	    for internal use only and should not be called directly from outside the module.
	'''
	# Variables - Global
	global Input_File

	#=============
	# Setup the environment
	#=============
	# Present the program header
	print("Advent of Code 2023, Day 1 - Problem 1 (Python)")

	# Check if the input file exists
	if not Path(Input_File).exists():
		print(f"Input file not found: {Input_File}")
	
	# Check if the input file is empty
	elif Path(Input_File).stat().st_size == 0:
		print(f"Input file is empty: {Input_File}")

#=============
# Functions - External
#=============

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

