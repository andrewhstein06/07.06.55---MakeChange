//Andrew Stein
//9/26/2023
//The purpose of this program is to allow the user to input a value and find the different denominations of the value




double dblenteredValue = 0;

int intTwenties = 0;
int intTens = 0;
int intFives = 0;
int intOnes = 0;

Console.Write("Enter Value 1: ");
dblenteredValue = Convert.ToDouble(Console.ReadLine());



intTwenties = (int)dblenteredValue / 20;
dblenteredValue = dblenteredValue % 20;
intTens = (int)dblenteredValue / 10;
dblenteredValue = dblenteredValue % 10;
intFives = (int)dblenteredValue / 5;
dblenteredValue = dblenteredValue % 5;
intOnes = (int)dblenteredValue / 1;

Console.WriteLine(intTwenties + " twenties, "+ intTens + " tens, "+ intFives + " fives, and "+ intOnes + " ones.");
