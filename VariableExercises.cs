using System;
using System.ComponentModel;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

public class VariableExercises
{
    public void IntegerTypes()
    {
        Console.WriteLine("Signed integral types:");

        Console.WriteLine($"sbyte  : {sbyte.MinValue} to {sbyte.MaxValue}");
        Console.WriteLine($"short  : {short.MinValue} to {short.MaxValue}");
        Console.WriteLine($"int    : {int.MinValue} to {int.MaxValue}");
        Console.WriteLine($"long   : {long.MinValue} to {long.MaxValue}");

        Console.WriteLine("");
        Console.WriteLine("Unsigned integral types:");

        Console.WriteLine($"byte   : {byte.MinValue} to {byte.MaxValue}");
        Console.WriteLine($"ushort : {ushort.MinValue} to {ushort.MaxValue}");
        Console.WriteLine($"uint   : {uint.MinValue} to {uint.MaxValue}");
        Console.WriteLine($"ulong  : {ulong.MinValue} to {ulong.MaxValue}");
    }

    public void FloatTypes()
    {
        Console.WriteLine("");
        Console.WriteLine("Floating point types:");
        Console.WriteLine($"float  : {float.MinValue} to {float.MaxValue} (with ~6-9 digits of precision)");
        Console.WriteLine($"double : {double.MinValue} to {double.MaxValue} (with ~15-17 digits of precision)");
        Console.WriteLine($"decimal: {decimal.MinValue} to {decimal.MaxValue} (with 28-29 digits of precision)");
    }

    public void ReferenceTypes()
    {
        int[] ref_A = new int[1];
        ref_A[0] = 2;
        int[] ref_B = ref_A;
        ref_B[0] = 5;

        Console.WriteLine("--Reference Types--");
        Console.WriteLine($"ref_A[0]: {ref_A[0]}");
        Console.WriteLine($"ref_B[0]: {ref_B[0]}");
    }

    public void CombineStringArray()
    {
        string[] values = { "12.3", "45", "ABC", "11", "DEF" };

        string stringValues = "";
        decimal numberValues = 0;
        decimal parsedNumber;


        for (int i = 0; i < values.Length; i++)
        {

            if (decimal.TryParse(values[i], out parsedNumber))
            {

                numberValues += parsedNumber;
            }
            else
            {
                stringValues += values[i];
            }
        }

        System.Console.WriteLine(numberValues);
        System.Console.WriteLine(stringValues);
    }

    public void DividingValues()
    {
        int value1 = 11;
        decimal value2 = 6.2m;
        float value3 = 4.3f;

        // Your code here to set result1
        // Hint: You need to round the result to nearest integer (don't just truncate)
        var result1 = Convert.ToInt32(value1 / value2);
        Console.WriteLine($"Divide value1 by value2, display the result as an int: {result1}");

        // Your code here to set result2
        var result2 = value2 / (decimal)value3;
        Console.WriteLine($"Divide value2 by value3, display the result as a decimal: {result2}");

        // Your code here to set result3
        var result3 = value3 / value1;
        Console.WriteLine($"Divide value3 by value1, display the result as a float: {result3}");
    }

    public void ReverseString()
    {
        string result = "";
        string pangram = "The quick brown fox jumps over the lazy dog";

        // split pangram into array of words, turn each word into char array, reverse char array
        string[] pangramWordArray = pangram.Split(" ");

        foreach (var word in pangramWordArray)
        {
            char[] pangramCharArray = word.ToCharArray();

            Array.Reverse(pangramCharArray);
            result += String.Join("", pangramCharArray) + " ";
        }

        System.Console.WriteLine(result);
    }

    public void ParseAndSortOrders()
    {
        string orderStream = "B123,C234,A345,C15,B177,G3003,C235,B179";

        //split string into array, sort, check length
        string[] orderStreamArray = orderStream.Split(",");
        Array.Sort(orderStreamArray);

        foreach (var item in orderStreamArray)
        {
            if (item.Length != 4)
            {
                System.Console.WriteLine(item + " -- Error");
            }
            else
            {
                System.Console.WriteLine(item);
            }
        }
    }

    public void FormLetter()
    {
        //         Dear Ms. Barros,
        // As a customer of our Magic Yield offering we are excited to tell you about a new financial product that would dramatically increase your return.

        // Currently, you own 2,975,000.00 shares at a return of 12.75%.

        // Our new product, Glorious Future offers a return of 13.13%.  Given your current volume, your potential profit would be $63,000,000.00.

        // Here's a quick comparison:

        // Magic Yield         12.75%   $55,000,000.00      
        // Glorious Future     13.13%   $63,000,000.00  

        string customerName = "Ms. Barros";

        string currentProduct = "Magic Yield";
        int currentShares = 2975000;
        decimal currentReturn = 0.1275m;
        decimal currentProfit = 55000000.0m;

        string newProduct = "Glorious Future";
        decimal newReturn = 0.13125m;
        decimal newProfit = 63000000.0m;

        System.Console.WriteLine($"\t Dear {customerName},");
        System.Console.WriteLine($"As a customer of our {currentProduct} offering we are excited to tell you about a new financial product that would dramatically increase your return. \n");
        System.Console.WriteLine($"Currently, you own {currentShares:N} shares at a return of {currentReturn:P}. \n");
        System.Console.WriteLine($"Our new product, {newProduct} offers a return of {newReturn:P}.  Given your current volume, your potential profit would be {newProfit:C}. \n");

        Console.WriteLine("Here's a quick comparison:\n");

        string comparisonMessage = string.Format("{0}", currentProduct).PadRight(20);
        comparisonMessage += string.Format("{0:P}", currentReturn).PadRight(10);
        comparisonMessage += string.Format("{0:C}\n", currentProfit);

        comparisonMessage += string.Format("{0}", newProduct).PadRight(20);
        comparisonMessage += string.Format("{0:P}", newReturn).PadRight(10);
        comparisonMessage += string.Format("{0:C}\n", newProfit);

        System.Console.WriteLine(comparisonMessage);

    }

    public void EditInputString()
    {
        const string input = "<div><h2>Widgets &trade;</h2><span>5000</span></div>";

        string quantity = "";
        string output = "";

        const string openSpan = "<span>";
        const string closeSpan = "</span>";

        int quantityStart = input.IndexOf(openSpan) + openSpan.Length; // + length of <span> so index at end of <span> tag
        int quantityEnd = input.IndexOf(closeSpan);
        int quantityLength = quantityEnd - quantityStart;
        quantity = input.Substring(quantityStart, quantityLength);
        quantity = $"Quantity: {quantity}";

        const string tradeSymbol = "&trade;";
        const string regSymbol = "&reg;";
        output = input.Replace(tradeSymbol, regSymbol);

        const string openDiv = "<div>";
        int divStart = output.IndexOf(openDiv);
        output = output.Remove(divStart, openDiv.Length);

        const string closeDiv = "</div>";
        int divCloseStart = output.IndexOf(closeDiv);
        output = "Output: " + output.Remove(divCloseStart, closeDiv.Length);

        Console.WriteLine(quantity);
        Console.WriteLine(output);
    }



}