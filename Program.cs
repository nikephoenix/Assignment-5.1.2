// See https://aka.ms/new-console-template for more information


/*Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.

Test Data :

Enter a number: 1234

Expected Output :

The sum of the digits of the number 1234 is : 10*/

public class DigitsSum
{
    static void Main()
    {
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        int sum = SumOfDigits(number);
        Console.WriteLine($"The sum of the digits of the number {number} is : {sum}");
    }

    static int SumOfDigits(int num)
    {
        int sum = 0;
        while (num != 0)
        {
            sum += num % 10;  // Get the last digit
            num /= 10;        // Remove the last digit

        }

        return sum;

    }


}



