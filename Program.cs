Console.WriteLine("Hello, World!");

//Methods
Random dice = new();
int num = dice.Next(1,7);
Console.WriteLine("Random num is " + num);

//Methods - Trial by fire
int firstValue = 500;
int secondValue = 600;
int largerValue = Math.Max(firstValue, secondValue);
Console.WriteLine($"Larger value out of first value {firstValue} and second value" +
                    $"{secondValue} are: {largerValue}.");



