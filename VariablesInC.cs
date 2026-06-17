using System;

namespace VariablesInC
{
  public class Variables
  {
    public void RenderFunc()
    {
      Console.WriteLine("Nothing Changes");
      string name = "John Doe";
      int age = 25;
      bool isAdmin = true;
      Console.WriteLine($"My name is {name}. \nI am {age} years old. \n{isAdmin} I am an Admin");


      int input = int.Parse(Console.ReadLine()!);
      if(input % 2 == 0)
      {
        Convert.ToInt32(input);
        Console.WriteLine($"{input} is an Even number");
      }
      else
      {
        Console.WriteLine($"{input} is an Odd number");
      }

      //string input = Console.ReadLine()!;
      // if (int.TryParse(input, out int number))
      // {
      //     Console.WriteLine($"Success! Your number is: {number}");
      // }
      // else
      // {
      //     Console.WriteLine($"Invalid input. Please enter a valid integer.");
      // }

      
      for (int i = 1; i <= 10; i++)
      {
        int number = 0;
        number += i ;
        Console.WriteLine(number);
      }

      int[] evenNumbers = {2, 4, 6, 8, 10, 11};
      int sum = 0;
      foreach (int item in evenNumbers)
      {
        Console.WriteLine(item);
        sum += item;
      }
       Console.WriteLine($"Sum of the is {sum}");
    }
  }
}