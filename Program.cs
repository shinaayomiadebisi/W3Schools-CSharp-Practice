// See https://aka.ms/new-console-template for more information
using System.Security.Cryptography.X509Certificates;
using VariablesInC;

internal class Program
{
  private static void Main(string[] args)
  {
    Console.WriteLine($"Hello, World!");
    // Single commend
    /* Multi comments */
    Variables variables = new Variables();
    variables.RenderFunc();
    Greet("Alice");
    static void Greet(string name){
      Console.WriteLine($"Hello {name}!");
    }
  }
}