public class MethodExercises
{
    public void tellFortune()
    {
        Random random = new Random();
        int luck = random.Next(100);

        string[] text = { "You have much to", "Today is a day to", "Whatever work you do", "This is an ideal time to" };
        string[] good = { "look forward to.", "try new things!", "is likely to succeed.", "accomplish your dreams!" };
        string[] bad = { "fear.", "avoid major decisions.", "may have unexpected outcomes.", "re-evaluate your life." };
        string[] neutral = { "appreciate.", "enjoy time with friends.", "should align with your values.", "get in tune with nature." };

        Console.WriteLine("A fortune teller whispers the following words:");
        string[] fortune = (luck > 75 ? good : (luck < 25 ? bad : neutral));
        for (int i = 0; i < 4; i++)
        {
            Console.Write($"{text[i]} {fortune[i]} ");
        }
    }

    public void displayEmails(string[,] emails, string domainType)
    {
        string domain = "";
        string firstName;
        string lastName;
        string firstInitials;

        if (domainType == "corporate")
        {
            domain = "contoso.com";
        }

        else if (domainType == "external")
        {
            domain = "hayworth.com";
        }

        else
        {
            System.Console.WriteLine("Incorrect domain type, exiting method.");
            return;
        }

        System.Console.WriteLine($"{domainType} emails: ");

        for (int i = 0; i < emails.GetLength(0); i++)
        {
            // display internal email addresses
            firstName = emails[i, 0].ToLower();
            lastName = emails[i, 1].ToLower();

            firstInitials = firstName[0..2].ToLower();
            System.Console.WriteLine($"{firstInitials}{lastName}@{domain}");
        }
    }

    public bool ShouldPlay()
    {
        var input = Console.ReadLine();

        if (input == "y" || input == "Y")
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void PlayGame()
    {
        Random random = new Random();
        var play = true;

        while (play)
        {
            var target = random.Next(1, 6);
            var roll = random.Next(1, 7);

            Console.WriteLine($"Roll a number greater than {target} to win!");
            Console.WriteLine($"You rolled a {roll}");
            Console.WriteLine(WinOrLose(target, roll));
            Console.WriteLine("\nPlay again? (Y/N)");

            play = ShouldPlay();
        }
    }

    public string WinOrLose(int target, int roll)
    {
        var gameResult = (target < roll) ? "You win." : "You lose.";

        return gameResult;
    }

}