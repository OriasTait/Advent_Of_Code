namespace ConsoleApp1
{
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

            //=============
            // Body
            //=============
            My_Program.Run_Day_1();
        } // static void Main(string[] args)
    } // internal class Program
} // namespace ConsoleApp1