using System.Reflection.Metadata;

Console.WriteLine("Price for small carpet is 250Egp");
Console.WriteLine("Price for big carpet is 350Egp");

//Prices
double smallCarpetPrice = 250;
double bigCarpetPrice = 350;
double taxRate = 0.14;

//User Input
Console.WriteLine("How many small carpets you want to wash? ");
int smallCarpet = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("How many big carpets you want to wash? ");
int bigCarpet = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("");

//Total price calculation
double smallTotal = smallCarpetPrice * smallCarpet;
Console.WriteLine($"total price before tax for small carpets is {smallTotal}");
double largeTotal = bigCarpetPrice * bigCarpet;
Console.WriteLine($"total price before tax for big carpets is {largeTotal}");
double subTotal = smallTotal + largeTotal;
Console.WriteLine($"Subtotal {subTotal}");

double tax = subTotal * taxRate;
Console.WriteLine($"Add-on taxes {tax}");
double total = subTotal + tax;
Console.WriteLine($"Total price after taxes {total}");
Console.WriteLine("");
Console.WriteLine("OFFER AVAILABLE FOR 30 DAYS");