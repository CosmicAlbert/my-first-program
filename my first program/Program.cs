using System;

class Program{
    static void Main(string[] args){

        double results;

        results = multiply(3, 1 , 6);
        Console.WriteLine(results);

    }

 
    static double multiply(params double [] prices )
    {
        double total = 0;

        foreach (double price in prices)
        {
            total = total + price;
        }
        return total;
    }


} 