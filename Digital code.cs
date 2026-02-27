using System;

public class Program
{
	
	static Random rand = new Random();
	
	public static void Main()
	{
		Console.Clear();

		string paper = "paper";
		string rock = "rock";
		string scissors = "scissors";
		int randomValue = rand.Next(0, 3);
		string input = Console.ReadLine();
		if (input == "Hi")
		{
			Console.WriteLine("Chose rps or tic tac toe or dont type one of these to exit");
			Console.ReadLine();
		}

		Console.ReadLine();
		if (randomValue == 0)
		{
			input = paper;
		}
		else if (randomValue == 1)
		{
			input = rock;
		}
		else if (randomValue == 2)
		{
			input = scissors;
		}

		Console.WriteLine(" The Computer Chosen " + randomNumberGenerator());
		Console.ReadLine();
		
		
		}
	
		static int randomNumberGenerator() {
		int randomValue = rand.Next(0, 3);
		return randomValue;
	}
}
