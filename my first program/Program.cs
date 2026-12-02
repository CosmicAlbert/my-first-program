Random random = new Random();
while (true)
{
    Console.Write("Enter ROCK, PAPER, or SCISSORS: ");
    string player = (Console.ReadLine() ?? "").ToUpper();

    if (player != "ROCK" &&
        player != "PAPER" &&
        player != "SCISSORS")
    {
        Console.WriteLine("Invalid input!");
        continue;
    }

    string computer = random.Next(1, 4) switch
    {
        1 => "ROCK",
        2 => "PAPER",
        3 => "SCISSORS",
        _ => ""
    };

    Console.WriteLine("Player: " + player);
    Console.WriteLine("Computer: " + computer);

    if (player == computer)
    {
        Console.WriteLine("It's a draw!");
    }
    else if (
        (player == "ROCK" && computer == "SCISSORS") ||
        (player == "PAPER" && computer == "ROCK") ||
        (player == "SCISSORS" && computer == "PAPER"))
    {
        Console.WriteLine("You win!");
    }
    else
    {
        Console.WriteLine("You lose!");
    }

    Console.Write("Would you like to play again? (Y/N): ");
    string answer = (Console.ReadLine() ?? "").ToUpper();

    if (answer != "Y")
    {
        break;
    }
}
Console.WriteLine("Thanks for playing!");