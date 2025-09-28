using System;

string[] parts = { "hydraulic pump", "PLC module", "servo motor" };

Console.WriteLine("Hello, welcome to the spare parts store!");

bool partAvailable = false;

while (!partAvailable)
{
    Console.Write("Which spare part do you need? ");
    string input = Console.ReadLine()?.Trim() ?? "";

    if (input == "Do you actually have any parts?" || input == "Is there anything in stock at all?")
    {
        Console.WriteLine($"We have {parts.Length} part(s)!");
        foreach (string p in parts)
        {
            Console.WriteLine(p);
        }
        continue;
    }

    bool found = false;
    foreach (string p in parts)
    {
        if (input == p)
        {
            Console.WriteLine($"I've got {p} here for you. Bye!");
            found = true;
            break;
        }
    }

    if (found)
    {
        partAvailable = true;
    }
    else
    {
        Console.WriteLine($"I am afraid we don’t have any {input} in the inventory.");
    }
}