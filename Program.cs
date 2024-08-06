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



