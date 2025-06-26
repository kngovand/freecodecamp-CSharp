using System;
using System.IO;
using System.Security.Cryptography;

var consoleExercises = new ConsoleExercises();
var animalShelter = new AnimalShelter();
var variableExercises = new VariableExercises();
var methodExercises = new MethodExercises();

//consoleExercises.ValidateInput();
//consoleExercises.FizzBuzz();
//consoleExercises.RandomUsage();

//animalShelter.StartAnimalShelter2();

//variableExercises.CombineStringArray();
//variableExercises.DividingValues();
//variableExercises.FormLetter();

//methodExercises.tellFortune();

#region Display Emails
// string[,] corporate =
// {
//             {"Robert", "Bavin"}, {"Simon", "Bright"},
//             {"Kim", "Sinclair"}, {"Aashrita", "Kamath"},
//             {"Sarah", "Delucchi"}, {"Sinan", "Ali"}
//         };

// string[,] external =
// {
//             {"Vinnie", "Ashton"}, {"Cody", "Dysart"},
//             {"Shay", "Lawrence"}, {"Daren", "Valdes"}
//         };

// methodExercises.displayEmails(corporate, "corporate");
// methodExercises.displayEmails(external, "external");
#endregion

#region Dice Game

    methodExercises = new MethodExercises();

    Console.WriteLine("Would you like to play? (Y/N)");

    if (methodExercises.ShouldPlay())
    {
        methodExercises.PlayGame();
    }

#endregion



