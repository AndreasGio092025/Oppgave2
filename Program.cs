




Console.WriteLine("Hello to get entry please do following");
Console.WriteLine("name the one of the three highest mountains in the world:");


string? inputLine = Console.ReadLine();

string guess = "";
if (inputLine != null)

{
    guess = inputLine.Trim().ToLower();
}

if (string.IsNullOrWhiteSpace(guess))
{
    Console.WriteLine("sorry you didn't enter anything try again");
    Console.ReadLine();
    return;

}

Dictionary<string, string> Mountains = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {

                    { "Mount Everest", "is correct"},
                    { "K2", "you got that right"  },
                    {"Kangchenjunga" , "good work" }

         };

if (Mountains.ContainsKey(guess))
{

    Console.WriteLine(Mountains[guess]);

    int CurrentHour = DateTime.Now.Hour;
    string greeting;
    switch (CurrentHour)

    {

        case int h when (h >= 7 && h <= 11):
            greeting = "Good Morning";
            break;

        case int h when (h >= 12 && h <= 17):
            greeting = "Good Evening";
            break;

        default:
            greeting = "Good Night";
            break;

    }

    Console.WriteLine("Welcome to the club! have a " + greeting + "!");
}
else
{

    Console.WriteLine("Sorry that's not one of the three highest mountains! try again");
}

Console.WriteLine("press any key to exit.. ");
Console.ReadKey();

























