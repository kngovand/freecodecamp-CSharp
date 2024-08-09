Console.WriteLine("Hello, World!");

#region Random Usage
    Random dice = new();
    int num = dice.Next(1,7);
    Console.WriteLine("Random num is " + num);
#endregion

#region If Else Statements
    Random random = new Random();
    int daysUntilExpiration = random.Next(12);
    int discountPercentage = 0;

    if (daysUntilExpiration == 0) {
        System.Console.WriteLine("Your subscription has expired.");
    }

    else if (daysUntilExpiration == 1) {
        System.Console.WriteLine("Your subscription expires within a day! Renew now and save 20%!");
        discountPercentage = 20;
    }

    else if (daysUntilExpiration <= 5) {
        System.Console.WriteLine($"Your subscription expires in {daysUntilExpiration} days. Renew now and save 10%!");
        discountPercentage = 10;
    }

    else if (daysUntilExpiration <= 10) {
        System.Console.WriteLine("Your subscription will expire soon. Renew now!");
    }

    if (discountPercentage > 0)
    {
        Console.WriteLine($"Renew now and save {discountPercentage}%.");
    }
#endregion

#region Arrays
    string[] fradulentOrderIds = {"B123", "C234", "A345", "C15", "B177", "G3003", "C235", "B179"};

    foreach (var item in fradulentOrderIds) 
    {
        if (item.StartsWith("B")) 
        {
            System.Console.WriteLine(item);
        }
    }
#endregion

#region Conditional Operators
    // Ex1
    // Use the Random class to generate a value.
    // Consider the range of numbers that is required.
    // Based on the value generated, use the conditional operator to display either heads or tails.
    // There should be a 50% chance that the result is either heads or tails.
    // Your code should be easy to read, but with as few lines as possible.
    // You should be able to accomplish the desired result in three lines of code.

    Random coin = new Random();
    int number = coin.Next(0,2);
    Console.WriteLine($"Number rolled: {(number == 0 ? "Heads" : "Tails")}");

    //Ex2
    // If the user is an Admin with a level greater than 55, output the message:
    // Welcome, Super Admin user.
    // If the user is an Admin with a level less than or equal to 55, output the message:
    // Welcome, Admin user.
    // If the user is a Manager with a level 20 or greater, output the message:
    // Contact an Admin for access.
    // If the user is a Manager with a level less than 20, output the message:
    // You do not have sufficient privileges.
    // If the user is not an Admin or a Manager, output the message:
    // You do not have sufficient privileges.

    string permission = "Admin|Manager";
    int level = 55;

    if (permission.Contains("Admin") && level < 55)
        System.Console.WriteLine("Welcome, Super Admin user.");
    
    else if (permission.Contains("Admin") && level >= 55)
        System.Console.WriteLine("Welcome, Admin user.");

     else if (permission.Contains("Manager") && level >= 20)
        System.Console.WriteLine("Contact an Admin for access.");

    else if (permission.Contains("Admin") && level < 20)
        System.Console.WriteLine("You do not have sufficient privileges.");     

    else if (!permission.Contains("Admin") || !permission.Contains("Maanger"))
        System.Console.WriteLine("You do not have sufficient privileges.");      





#endregion



