using ConsoleAppTest.Model;
using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text.RegularExpressions;

class Program
{
    static void Main(string[] args)
    {

        InputModel req = new InputModel();

        Console.Write("Enter a number: ");
        req.numbers = Console.ReadLine();
        var results = new List<ValidationResult>();
        var context = new ValidationContext(req);

        bool isValid = Validator.TryValidateObject(
            req, context, results, validateAllProperties: true);

        if (!isValid)
        {
            foreach (var error in results)
            {
                Console.WriteLine($"Error: {error.ErrorMessage}");
            }
            return;
        }
        if (req.numbers.Contains('.') || req.numbers.Contains(','))
        {
            req.numbers = req.numbers.Replace(".", "").Replace(",", "");
        }
        req.originNumbers = int.Parse(req.numbers);
        req.reverseNumbers = ReverseNumber(req.numbers);

        Console.WriteLine($"reverse number : {req.reverseNumbers} and difference {Math.Abs(req.originNumbers - req.reverseNumbers)}");
    }
    static int ReverseNumber(string n)
    {
        char[] arr = n.ToCharArray();
        Array.Reverse(arr);
        return int.Parse(new string(arr));
    }
}
