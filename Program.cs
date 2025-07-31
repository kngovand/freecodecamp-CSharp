using System;
using System.IO;
using System.Security.Cryptography;

var consoleExercises = new ConsoleExercises();
var animalShelter = new AnimalShelter();
var variableExercises = new VariableExercises();
var methodExercises = new MethodExercises();
var debugExercises = new DebugExercises();

//consoleExercises.ValidateInput();
//consoleExercises.FizzBuzz();
//consoleExercises.RandomUsage();

//animalShelter.StartAnimalShelter2();

//variableExercises.CombineStringArray();
//variableExercises.DividingValues();
//variableExercises.FormLetter();

//methodExercises.tellFortune();

// #region Display Emails
// // string[,] corporate =
// // {
// //             {"Robert", "Bavin"}, {"Simon", "Bright"},
// //             {"Kim", "Sinclair"}, {"Aashrita", "Kamath"},
// //             {"Sarah", "Delucchi"}, {"Sinan", "Ali"}
// //         };

// // string[,] external =
// // {
// //             {"Vinnie", "Ashton"}, {"Cody", "Dysart"},
// //             {"Shay", "Lawrence"}, {"Daren", "Valdes"}
// //         };

// // methodExercises.displayEmails(corporate, "corporate");
// // methodExercises.displayEmails(external, "external");
// #endregion

// #region Dice Game

//     methodExercises = new MethodExercises();

//     Console.WriteLine("Would you like to play? (Y/N)");

//     if (methodExercises.ShouldPlay())
//     {
//         methodExercises.PlayGame();
//     }
// #endregion


try
{
    Process1();
}
catch
{
    Console.WriteLine("An exception has occurred");
}

Console.WriteLine("Exit program");

static void Process1()
{
    WriteMessage();
}

static void WriteMessage()
{
    double float1 = 3000.0;
    double float2 = 0.0;
    int number1 = 3000;
    int number2 = 0;

    Console.WriteLine(float1 / float2);
    Console.WriteLine(number1 / number2);
}
