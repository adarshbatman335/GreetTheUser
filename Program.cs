// Import the .NET tools
using System;

// A container for our program
class GreetUser
{
    // The starting point of the program
    static void Main()
    {
        // Ask the user for their name
        Console.WriteLine("Hello! What is your name?");

        // Read the name that the user types in and store it in a variable
        string userName = Console.ReadLine();

        // Say hello to the user by name
        Console.WriteLine("It's a pleasure to meet you, " + userName + "!");
    }
}