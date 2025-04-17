using System;
using System.IO;
using System.Security.Cryptography;

Console.WriteLine("Hello, TestProject!");

#region AnimalShelter2

// the ourAnimals array will store the following: 
string animalSpecies = "";
string animalID = "";
string animalAge = "";
string animalPhysicalDescription = "";
string animalPersonalityDescription = "";
string animalNickname = "";

// variables that support data entry
int maxPets = 8;
string? readResult;
string menuSelection = "";
int petCount = 0;
string anotherPet = "y";
bool validEntry = false;
int petAge = 0;

// array used to store runtime data, there is no persisted data
string[,] ourAnimals = new string[maxPets, 6];

// create some initial ourAnimals array entries
for (int i = 0; i < maxPets; i++)
{
    switch (i)
    {
        case 0:
            animalSpecies = "dog";
            animalID = "d1";
            animalAge = "2";
            animalPhysicalDescription = "medium sized cream colored female golden retriever weighing about 65 pounds. housebroken.";
            animalPersonalityDescription = "loves to have her belly rubbed and likes to chase her tail. gives lots of kisses.";
            animalNickname = "lola";
            break;

        case 1:
            animalSpecies = "dog";
            animalID = "d2";
            animalAge = "9";
            animalPhysicalDescription = "large reddish-brown male golden retriever weighing about 85 pounds. housebroken.";
            animalPersonalityDescription = "loves to have his ears rubbed when he greets you at the door, or at any time! loves to lean-in and give doggy hugs.";
            animalNickname = "loki";
            break;

        case 2:
            animalSpecies = "cat";
            animalID = "c3";
            animalAge = "1";
            animalPhysicalDescription = "small white female weighing about 8 pounds. litter box trained.";
            animalPersonalityDescription = "friendly";
            animalNickname = "Puss";
            break;

        case 3:
            animalSpecies = "cat";
            animalID = "c4";
            animalAge = "?";
            animalPhysicalDescription = "";
            animalPersonalityDescription = "";
            animalNickname = "";

            break;

        default:
            animalSpecies = "";
            animalID = "";
            animalAge = "";
            animalPhysicalDescription = "";
            animalPersonalityDescription = "";
            animalNickname = "";
            break;

    }

    ourAnimals[i, 0] = "ID #: " + animalID;
    ourAnimals[i, 1] = "Species: " + animalSpecies;
    ourAnimals[i, 2] = "Age: " + animalAge;
    ourAnimals[i, 3] = "Nickname: " + animalNickname;
    ourAnimals[i, 4] = "Physical description: " + animalPhysicalDescription;
    ourAnimals[i, 5] = "Personality: " + animalPersonalityDescription;
}

// display the top-level menu options
do
{
    Console.Clear();

    Console.WriteLine("Welcome to the Contoso PetFriends app. Your main menu options are:");
    Console.WriteLine(" 1. List all of our current pet information");
    Console.WriteLine(" 2. Add a new animal friend to the ourAnimals array");
    Console.WriteLine(" 3. Ensure animal ages and physical descriptions are complete");
    Console.WriteLine(" 4. Ensure animal nicknames and personality descriptions are complete");
    Console.WriteLine(" 5. Edit an animal’s age");
    Console.WriteLine(" 6. Edit an animal’s personality description");
    Console.WriteLine(" 7. Display all cats with a specified characteristic");
    Console.WriteLine(" 8. Display all dogs with a specified characteristic");
    Console.WriteLine();
    Console.WriteLine("Enter your selection number (or type Exit to exit the program)");

    readResult = Console.ReadLine();
    if (readResult != null)
    {
        menuSelection = readResult.ToLower();
        // NOTE: We could put a do statement around the menuSelection entry to ensure a valid entry, but we
        //  use a conditional statement below that only processes the valid entry values, so the do statement 
        //  is not required here. 
    }

    // use switch-case to process the selected menu option
    switch (menuSelection)
    {
        case "1":
            // List all of our current pet information
            for (int i = 0; i < maxPets; i++)
            {
                if (ourAnimals[i, 0] != "ID #: ")
                {
                    Console.WriteLine();
                    for (int j = 0; j < 6; j++)
                    {
                        Console.WriteLine(ourAnimals[i, j].ToString());
                    }
                }
            }
            Console.WriteLine("\n\rPress the Enter key to continue");
            readResult = Console.ReadLine();

            break;

        case "2":
            // Add a new animal friend to the ourAnimals array
            //
            // The ourAnimals array contains
            //    1. the species (cat or dog). a required field
            //    2. the ID number - for example C17
            //    3. the pet's age. can be blank at initial entry.
            //    4. the pet's nickname. can be blank.
            //    5. a description of the pet's physical appearance. can be blank.
            //    6. a description of the pet's personality. can be blank.

            anotherPet = "y";
            petCount = 0;
            for (int i = 0; i < maxPets; i++)
            {
                if (ourAnimals[i, 0] != "ID #: ")
                {
                    petCount += 1;
                }
            }

            if (petCount < maxPets)
            {
                Console.WriteLine($"We currently have {petCount} pets that need homes. We can manage {(maxPets - petCount)} more.");
            }

            while (anotherPet == "y" && petCount < maxPets)
            {
                // get species (cat or dog) - string animalSpecies is a required field 
                do
                {
                    Console.WriteLine("\n\rEnter 'dog' or 'cat' to begin a new entry");
                    readResult = Console.ReadLine();
                    if (readResult != null)
                    {
                        animalSpecies = readResult.ToLower();
                        if (animalSpecies != "dog" && animalSpecies != "cat")
                        {
                            //Console.WriteLine($"You entered: {animalSpecies}.");
                            validEntry = false;
                        }
                        else
                        {
                            validEntry = true;
                        }
                    }
                } while (validEntry == false);

                // build the animal the ID number - for example C1, C2, D3 (for Cat 1, Cat 2, Dog 3)
                animalID = animalSpecies.Substring(0, 1) + (petCount + 1).ToString();

                // get the pet's age. can be ? at initial entry.
                do
                {
                    Console.WriteLine("Enter the pet's age or enter ? if unknown");
                    readResult = Console.ReadLine();
                    if (readResult != null)
                    {
                        animalAge = readResult;
                        if (animalAge != "?")
                        {
                            validEntry = int.TryParse(animalAge, out petAge);
                        }
                        else
                        {
                            validEntry = true;
                        }
                    }
                } while (validEntry == false);


                // get a description of the pet's physical appearance - animalPhysicalDescription can be blank.
                do
                {
                    Console.WriteLine("Enter a physical description of the pet (size, color, gender, weight, housebroken)");
                    readResult = Console.ReadLine();
                    if (readResult != null)
                    {
                        animalPhysicalDescription = readResult.ToLower();
                        if (animalPhysicalDescription == "")
                        {
                            animalPhysicalDescription = "tbd";
                        }
                    }
                } while (validEntry == false);


                // get a description of the pet's personality - animalPersonalityDescription can be blank.
                do
                {
                    Console.WriteLine("Enter a description of the pet's personality (likes or dislikes, tricks, energy level)");
                    readResult = Console.ReadLine();
                    if (readResult != null)
                    {
                        animalPersonalityDescription = readResult.ToLower();
                        if (animalPersonalityDescription == "")
                        {
                            animalPersonalityDescription = "tbd";
                        }
                    }
                } while (validEntry == false);


                // get the pet's nickname. animalNickname can be blank.
                do
                {
                    Console.WriteLine("Enter a nickname for the pet");
                    readResult = Console.ReadLine();
                    if (readResult != null)
                    {
                        animalNickname = readResult.ToLower();
                        if (animalNickname == "")
                        {
                            animalNickname = "tbd";
                        }
                    }
                } while (validEntry == false);

                // store the pet information in the ourAnimals array (zero based)
                ourAnimals[petCount, 0] = "ID #: " + animalID;
                ourAnimals[petCount, 1] = "Species: " + animalSpecies;
                ourAnimals[petCount, 2] = "Age: " + animalAge;
                ourAnimals[petCount, 3] = "Nickname: " + animalNickname;
                ourAnimals[petCount, 4] = "Physical description: " + animalPhysicalDescription;
                ourAnimals[petCount, 5] = "Personality: " + animalPersonalityDescription;

                // increment petCount (the array is zero-based, so we increment the counter after adding to the array)
                petCount = petCount + 1;

                // check maxPet limit
                if (petCount < maxPets)
                {
                    // another pet?
                    Console.WriteLine("Do you want to enter info for another pet (y/n)");
                    do
                    {
                        readResult = Console.ReadLine();
                        if (readResult != null)
                        {
                            anotherPet = readResult.ToLower();
                        }

                    } while (anotherPet != "y" && anotherPet != "n");
                }
                //NOTE: The value of anotherPet (either "y" or "n") is evaluated in the while statement expression - at the top of the while loop
            }

            if (petCount >= maxPets)
            {
                Console.WriteLine("We have reached our limit on the number of pets that we can manage.");
                Console.WriteLine("Press the Enter key to continue.");
                readResult = Console.ReadLine();
            }

            break;

        case "3":
            // Ensure animal ages and physical descriptions are complete

            for (int i = 0; i < maxPets; i++)
            {
                //Age check
                if (ourAnimals[i, 2] == "Age: ?" && ourAnimals[i, 0] != "ID #: ") {
                    do {
                        
                        System.Console.WriteLine($"Enter an age for {ourAnimals[i, 0]}");
                        readResult = Console.ReadLine();

                        // Check if user entry is a valid integer
                        if (readResult != null) {
                            validEntry = int.TryParse(readResult, out petAge);
                        }

                        // Set new age to the animal
                        ourAnimals[i, 2] = "Age: " + petAge;

                        //System.Console.WriteLine(age);
                        //invalid entry turns into 0

                    } while (validEntry == false);
                }

                //Description check
                if (ourAnimals[i, 4] == "Physical description: " && ourAnimals[i, 0] != "ID #: ") {
                    do {
                        System.Console.WriteLine($"Enter a physical description for {ourAnimals[i, 0]} (size, color, breed, gender, weight, housebroken) ");
                        //System.Console.WriteLine("index: " + i);
                        readResult = Console.ReadLine();

                        if (readResult == "") 
                        {
                            validEntry = false;
                        }
                        else {
                            animalPhysicalDescription = readResult.ToLower();
                            validEntry = true;
                        }

                    } while (validEntry == false);

                    ourAnimals[i, 4] = "Physical description: " + animalPhysicalDescription;

                }
            }

            System.Console.WriteLine("Age and physical description fields are complete for all of our friends. ");
            Console.WriteLine("Press the Enter key to continue.");
            readResult = Console.ReadLine();
            break;

        case "4":
            // Ensure animal nicknames and personality descriptions are complete
            Console.WriteLine("Challenge Project - please check back soon to see progress.");
            Console.WriteLine("Press the Enter key to continue.");
            readResult = Console.ReadLine();
            break;

        case "5":
            // Edit an animal’s age");
            Console.WriteLine("UNDER CONSTRUCTION - please check back next month to see progress.");
            Console.WriteLine("Press the Enter key to continue.");
            readResult = Console.ReadLine();
            break;

        case "6":
            // Edit an animal’s personality description");
            Console.WriteLine("UNDER CONSTRUCTION - please check back next month to see progress.");
            Console.WriteLine("Press the Enter key to continue.");
            readResult = Console.ReadLine();
            break;

        case "7":
            // Display all cats with a specified characteristic
            Console.WriteLine("UNDER CONSTRUCTION - please check back next month to see progress.");
            Console.WriteLine("Press the Enter key to continue.");
            readResult = Console.ReadLine();
            break;

        case "8":
            // Display all dogs with a specified characteristic
            Console.WriteLine("UNDER CONSTRUCTION - please check back next month to see progress.");
            Console.WriteLine("Press the Enter key to continue.");
            readResult = Console.ReadLine();
            break;

        default:
            break;
    }

} while (menuSelection != "exit");

#endregion

// #region Random Usage
//     Random dice = new();
//     int num = dice.Next(1,7);
//     Console.WriteLine("Random num is " + num);

//     //Code challenge
//     int firstValue = 500;
//     int secondValue = 600;
//     int largerValue = (firstValue > secondValue) ? firstValue : secondValue;
//     largerValue = Math.Max(firstValue, secondValue);

// Console.WriteLine(largerValue);

// #endregion

// #region If Else Statements

//     Random random = new Random();
//     int daysUntilExpiration = random.Next(12);
//     int discountPercentage = 0;

//     if (daysUntilExpiration == 0) {
//         System.Console.WriteLine("Your subscription has expired.");
//     }

//     else if (daysUntilExpiration == 1) {
//         System.Console.WriteLine("Your subscription expires within a day! Renew now and save 20%!");
//         discountPercentage = 20;
//     }

//     else if (daysUntilExpiration <= 5) {
//         System.Console.WriteLine($"Your subscription expires in {daysUntilExpiration} days. Renew now and save 10%!");
//         discountPercentage = 10;
//     }

//     else if (daysUntilExpiration <= 10) {
//         System.Console.WriteLine("Your subscription will expire soon. Renew now!");
//     }

//     if (discountPercentage > 0)
//     {
//         Console.WriteLine($"Renew now and save {discountPercentage}%.");
//     }
// #endregion

// #region Arrays
// string[] fradulentOrderIds = { "B123", "C234", "A345", "C15", "B177", "G3003", "C235", "B179" };

// foreach (var item in fradulentOrderIds)
// {
//     if (item.StartsWith("B"))
//     {
//         System.Console.WriteLine(item);
//     }
// }
//#endregion

// #region Conditional Operators
// // Exercise 1
// // Use the Random class to generate a value.
// // Consider the range of numbers that is required.
// // Based on the value generated, use the conditional operator to display either heads or tails.
// // There should be a 50% chance that the result is either heads or tails.
// // Your code should be easy to read, but with as few lines as possible.
// // You should be able to accomplish the desired result in three lines of code.

// Random coin = new Random();
// int number2 = coin.Next(0,2);
// Console.WriteLine($"Number rolled: {(number2 == 0 ? "Heads" : "Tails")}");

// // Exercise 2
// // If the user is an Admin with a level greater than 55, output the message:
// // Welcome, Super Admin user.
// // If the user is an Admin with a level less than or equal to 55, output the message:
// // Welcome, Admin user.
// // If the user is a Manager with a level 20 or greater, output the message:
// // Contact an Admin for access.
// // If the user is a Manager with a level less than 20, output the message:
// // You do not have sufficient privileges.
// // If the user is not an Admin or a Manager, output the message:
// // You do not have sufficient privileges.

// string permission = "Admin|Manager";
// int level = 55;

// if (permission.Contains("Admin") && level < 55)
//     System.Console.WriteLine("Welcome, Super Admin user.");

// else if (permission.Contains("Admin") && level >= 55)
//     System.Console.WriteLine("Welcome, Admin user.");

//  else if (permission.Contains("Manager") && level >= 20)
//     System.Console.WriteLine("Contact an Admin for access.");

// else if (permission.Contains("Admin") && level < 20)
//     System.Console.WriteLine("You do not have sufficient privileges.");     

// else if (!permission.Contains("Admin") || !permission.Contains("Maanger"))
//     System.Console.WriteLine("You do not have sufficient privileges.");      
// #endregion

// #region Variable Scope and Logic
//     int[] numbers = { 4, 8, 15, 16, 23, 42 };
//     int total = 0;
//     bool found = false;

//     foreach (var number in numbers)
//     {
//         total += number;
//         if (number == 42)
//             found = true;
//     }

//     if (found)
//         Console.WriteLine("Set contains 42");

//     Console.WriteLine($"Total: {total}");
// #endregion

// #region Switch Case
//     // SKU = Stock Keeping Unit. 
//     // SKU value format: <product #>-<2-letter color code>-<size code>
//     string sku = "01-MN-L";

//     string[] product = sku.Split('-');

//     string type = "";
//     string color = "";
//     string size = "";

//     switch (product[0]) 
//     {
//         case "01":
//             type = "Sweat shirt";
//             break;
//         case "02":
//             type = "T shirt";
//             break;
//         case "03":
//             type = "Sweat pants";
//             break;
//         default:
//             type = "Other";
//             break;
//     }

//     switch (product[1]) 
//     {
//         case "BL":
//             color = "Black";
//             break;
//         case "MN":
//             color = "Marroon";
//             break;
//         default:
//             color = "White";
//             break;    
//     }

//     switch (product[2])
//     {
//         case "S":
//             size = "Small";
//             break;
//         case "M":
//             size = "Medium";
//             break;
//         case "L":
//             size = "Large";
//             break;
//         default:
//             size = "One size fits all";
//             break; 
//     }

//     Console.WriteLine($"Product: {size} {color} {type}");

// #endregion

// #region FizzBuzz
// // Output values from 1 to 100, one number per line, inside the code block of an iteration statement.
// // When the current value is divisible by 3, print the term Fizz next to the number.
// // When the current value is divisible by 5, print the term Buzz next to the number.
// // When the current value is divisible by both 3 and 5, print the term FizzBuzz next to the number.

// for (int i = 1; i <= 100; i++)
// {
//     if (i % 3 == 0 && i % 5 == 0)
//         System.Console.WriteLine($"{i} FizzBuzz");

//     else if (i % 3 == 0)
//         System.Console.WriteLine($"{i} Fizz");

//     else if (i % 5 == 0)
//         System.Console.WriteLine($"{i} Buzz");        
// }
// #endregion

// #region Dungeons & Dragons
// // You must use either the do-while statement or the while statement as an outer game loop.
// // The hero and the monster start with 10 health points.
// // All attacks are a value between 1 and 10.
// // The hero attacks first.
// // Print the amount of health the monster lost and their remaining health.
// // If the monster's health is greater than 0, it can attack the hero.
// // Print the amount of health the hero lost and their remaining health.
// // Continue this sequence of attacking until either the monster's health or hero's health is zero or less.
// // Print the winner.

//     Random dice2 = new();

//     int hero = 10, monster = 10;
//     int dmgPts = 0;

//     bool heroTurn = true;

//     do
//     {
//         dmgPts = dice2.Next(0,11);

//         if (heroTurn == true) 
//         {
//             monster = monster - dmgPts;
//             System.Console.WriteLine($"Hero hits monster for {dmgPts} points. Hero: {hero} | Monster: {monster}");
//             heroTurn = false;
//         }

//         else 
//         {
//             hero = hero - dmgPts;
//             System.Console.WriteLine($"Monster hits hero for {dmgPts} points. Hero: {hero} | Monster: {monster}");
//             heroTurn = true;
//         }

//     } while ((hero > 0) && (monster > 0));

//     if (hero == 0)
//         System.Console.WriteLine("Monster wins.");
//     else
//         System.Console.WriteLine("Hero wins.");

// #endregion

// #region Validate Input
// // Your solution must include either a do-while or while iteration.

// // Before the iteration block:
// // Your solution must use a Console.WriteLine() statement to prompt the user for an integer value between 5 and 10.

// // Inside the iteration block:
// // Your solution must use a Console.ReadLine() statement to obtain input from the user.
// // Your solution must ensure that the input is a valid representation of an integer.
// // If the integer value isn't between 5 and 10, your code must use a Console.WriteLine() statement to prompt the user for an integer value between 5 and 10.
// // Your solution must ensure that the integer value is between 5 and 10 before exiting the iteration.
// // Below (after) the iteration code block: your solution must use a Console.WriteLine() statement to inform the user that their input value has been accepted.

//     int numericValue = 0;
//     bool validNumber = false;

//     string readResult;
//     bool validEntry = false;

//     Console.WriteLine("Enter a valid integer between 5 and 10:");
//     do
//     {
//         readResult = Console.ReadLine();
//         validNumber = int.TryParse(readResult, out numericValue);

//         if (readResult != null && validNumber != false)
//         {
//             if (numericValue >= 5 && numericValue <= 10)
//             {
//                 validEntry = true;
//                 Console.WriteLine($"Good job, your number is: {numericValue}.");

//             }
//             else
//             {
//                 Console.WriteLine("Your input is invalid, please try again.");
//             }
//         }
//     } while (validEntry == false);

// #endregion

// #region Validate String
// // Your solution must include either a do-while or while iteration.

// // Before the iteration block: your solution must use a Console.WriteLine() statement to prompt the user for one of three role names: Administrator, Manager, or User.

// // Inside the iteration block:
// // Your solution must use a Console.ReadLine() statement to obtain input from the user.
// // Your solution must ensure that the value entered matches one of the three role options.
// // Your solution should use the Trim() method on the input value to ignore leading and trailing space characters.
// // Your solution should use the ToLower() method on the input value to ignore case.
// // If the value entered isn't a match for one of the role options, your code must use a Console.WriteLine() statement to prompt the user for a valid entry.
// // Below (after) the iteration code block: Your solution must use a Console.WriteLine() statement to inform the user that their input value has been accepted.

//     string? userInput;
//     bool validInput = false;

//     System.Console.WriteLine("Enter role: Administrator, Manager, or User...");

//     do 
//     {
//         userInput = Console.ReadLine();

//         if (userInput != null) 
//         {
//             userInput = userInput.Trim();

//             if (userInput.ToLower() == "administrator") 
//             {
//                 System.Console.WriteLine("You chose Administrator.");
//                 validInput = true;
//             }
//             else if (userInput.ToLower() == "manager") 
//             {
//                 System.Console.WriteLine("You chose Manager.");
//                 validInput = true;
//             }
//             else if (userInput.ToLower() == "user") 
//             {
//                 System.Console.WriteLine("You chose User.");
//                 validInput = true;
//             }
//             else 
//             {
//                 System.Console.WriteLine("Try again...");
//             }          
//         }
//     } while (validInput == false);

// #endregion

// #region Array Contents
// Your solution must declare an integer variable named periodLocation that can be used to hold the location of the period character within a string.

// Your solution must include an outer foreach or for loop that can be used to process each string element in the array. The string variable that you'll process inside the loops should be named myString.
// In the outer loop, your solution must use the IndexOf() method of the String class to get the location of the first period character in the myString variable. The method call should be similar to: myString.IndexOf("."). If there's no period character in the string, a value of -1 will be returned.

// Your solution must include an inner do-while or while loop that can be used to process the myString variable.

// In the inner loop, your solution must extract and display (write to the console) each sentence that is contained in each of the strings that are processed.
// In the inner loop, your solution must not display the period character.
// In the inner loop, your solution must use the Remove(), Substring(), and TrimStart() methods to process the string information.

//     string[] myStrings = new string[2] { "I like pizza. I like roast chicken. I like salad", "I like all three of the menu choices" };

//     foreach (var item in myStrings)
//     {
//         item.Substring(0);
//     }
//#endregion

// #region AnimalShelter

//     // the ourAnimals array will store the following: 
//     string animalSpecies = "";
//     string animalID = "";
//     string animalAge = "";
//     string animalPhysicalDescription = "";
//     string animalPersonalityDescription = "";
//     string animalNickname = "";

//     // variables that support data entry
//     int maxPets = 8;
//     string? readResult;
//     string menuSelection = "";

//     // array used to store runtime data, there is no persisted data
//     string[,] ourAnimals = new string[maxPets, 6];

//     // TODO: Convert the if-elseif-else construct to a switch statement

//     // create some initial ourAnimals array entries
//     for (int i = 0; i < maxPets; i++)
//     {
//         switch (i)
//         {
//             case 0:
//                 animalSpecies = "dog";
//                 animalID = "d1";
//                 animalAge = "2";
//                 animalPhysicalDescription = "medium sized cream colored female golden retriever weighing about 65 pounds. housebroken.";
//                 animalPersonalityDescription = "loves to have her belly rubbed and likes to chase her tail. gives lots of kisses.";
//                 animalNickname = "lola";
//                 break;
//             case 1:
//                 animalSpecies = "dog";
//                 animalID = "d2";
//                 animalAge = "9";
//                 animalPhysicalDescription = "large reddish-brown male golden retriever weighing about 85 pounds. housebroken.";
//                 animalPersonalityDescription = "loves to have his ears rubbed when he greets you at the door, or at any time! loves to lean-in and give doggy hugs.";
//                 animalNickname = "loki";
//                 break;
//             case 2:
//                 animalSpecies = "cat";
//                 animalID = "c3";
//                 animalAge = "1";
//                 animalPhysicalDescription = "small white female weighing about 8 pounds. litter box trained.";
//                 animalPersonalityDescription = "friendly";
//                 animalNickname = "Puss";
//                 break;
//             case 3:
//                 animalSpecies = "cat";
//                 animalID = "c4";
//                 animalAge = "?";
//                 animalPhysicalDescription = "";
//                 animalPersonalityDescription = "";
//                 animalNickname = "";
//                 break;
//             default:
//                 animalSpecies = "";
//                 animalID = "";
//                 animalAge = "";
//                 animalPhysicalDescription = "";
//                 animalPersonalityDescription = "";
//                 animalNickname = "";
//                 break;
//         }
//         // replacing with switch case
//         // if (i == 0)
//         // {
//         //     animalSpecies = "dog";
//         //     animalID = "d1";
//         //     animalAge = "2";
//         //     animalPhysicalDescription = "medium sized cream colored female golden retriever weighing about 65 pounds. housebroken.";
//         //     animalPersonalityDescription = "loves to have her belly rubbed and likes to chase her tail. gives lots of kisses.";
//         //     animalNickname = "lola";
//         // }
//         // else if (i == 1)
//         // {
//         //     animalSpecies = "dog";
//         //     animalID = "d2";
//         //     animalAge = "9";
//         //     animalPhysicalDescription = "large reddish-brown male golden retriever weighing about 85 pounds. housebroken.";
//         //     animalPersonalityDescription = "loves to have his ears rubbed when he greets you at the door, or at any time! loves to lean-in and give doggy hugs.";
//         //     animalNickname = "loki";
//         // }
//         // else if (i == 2)
//         // {
//         //     animalSpecies = "cat";
//         //     animalID = "c3";
//         //     animalAge = "1";
//         //     animalPhysicalDescription = "small white female weighing about 8 pounds. litter box trained.";
//         //     animalPersonalityDescription = "friendly";
//         //     animalNickname = "Puss";
//         // }
//         // else if (i == 3)
//         // {
//         //     animalSpecies = "cat";
//         //     animalID = "c4";
//         //     animalAge = "?";
//         //     animalPhysicalDescription = "";
//         //     animalPersonalityDescription = "";
//         //     animalNickname = "";
//         // }
//         // else
//         // {
//         //     animalSpecies = "";
//         //     animalID = "";
//         //     animalAge = "";
//         //     animalPhysicalDescription = "";
//         //     animalPersonalityDescription = "";
//         //     animalNickname = "";
//         //}

//         ourAnimals[i, 0] = "ID #: " + animalID;
//         ourAnimals[i, 1] = "Species: " + animalSpecies;
//         ourAnimals[i, 2] = "Age: " + animalAge;
//         ourAnimals[i, 3] = "Nickname: " + animalNickname;
//         ourAnimals[i, 4] = "Physical description: " + animalPhysicalDescription;
//         ourAnimals[i, 5] = "Personality: " + animalPersonalityDescription;
//     }

//     // display the top-level menu options
//     do
//     {
//         Console.Clear();

//         Console.WriteLine("Welcome to the Contoso PetFriends app. Your main menu options are:");
//         Console.WriteLine(" 1. List all of our current pet information");
//         Console.WriteLine(" 2. Add a new animal friend to the ourAnimals array");
//         Console.WriteLine(" 3. Ensure animal ages and physical descriptions are complete");
//         Console.WriteLine(" 4. Ensure animal nicknames and personality descriptions are complete");
//         Console.WriteLine(" 5. Edit an animal’s age");
//         Console.WriteLine(" 6. Edit an animal’s personality description");
//         Console.WriteLine(" 7. Display all cats with a specified characteristic");
//         Console.WriteLine(" 8. Display all dogs with a specified characteristic");
//         Console.WriteLine();
//         Console.WriteLine("Enter your selection number (or type Exit to exit the program)");

//         readResult = Console.ReadLine();
//         if (readResult != null)
//         {
//             menuSelection = readResult.ToLower();
//         }

//         // Console.WriteLine($"You selected menu option {menuSelection}.");
//         // Console.WriteLine("Press the Enter key to continue");

//         // // pause code execution
//         // readResult = Console.ReadLine();

//         switch (menuSelection)
//         {
//             case "1":
//                 // List all of our current pet information
//                 for (int i = 0; i < maxPets; i++)
//                 {
//                     if (ourAnimals[i, 0] != "ID #: ")
//                     {
//                         //System.Console.WriteLine(ourAnimals[i,0]);
//                         for (int j = 0; j < 6; j++)
//                         {
//                             System.Console.WriteLine(ourAnimals[i, j]);
//                         }
//                     }
//                 }
//                 Console.WriteLine("Press the Enter key to continue.");
//                 readResult = Console.ReadLine();
//                 break;

//             case "2":
//                 string anotherPet = "y";
//                 int petCount = 0;

//                 for (int i = 0; i < maxPets; i++)
//                 {
//                     if (ourAnimals[i, 0] != "ID #: ")
//                     {
//                         petCount += 1;
//                     }
//                 }
//                 if (petCount < maxPets)
//                 {
//                     Console.WriteLine($"We currently have {petCount} pets that need homes. We can manage {(maxPets - petCount)} more.");
//                 }

//                 Console.WriteLine("Press the Enter key to continue.");
//                 readResult = Console.ReadLine();

//                 break;

//             case "3":
//                 break;

//             case "4":
//                 break;

//             case "5":
//                 break;

//             case "6":
//                 break;

//             case "7":
//                 break;

//             case "8":
//                 break;
//             default:
//                 break;

//         }
//     }
//     while (menuSelection != "exit");

// #endregion