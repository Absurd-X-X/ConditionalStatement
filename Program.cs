// See https://aka.ms/new-console-template for more information
void ExchangeIfGreater(int number, int secnumber)
{
    int a = 0;
    if (number > secnumber)
    {
        a = number;
        number = secnumber;
        secnumber = a;
    }
}

ExchangeIfGreater(3, 3);


// no 3
// int BiggestOfThree(int a, int b, int c)
// {
//     int highest = a;
//     if (b > highest)
//     {
//         highest = b;
//     }

//     if (c > highest)
//     {
//         highest = c;
//     }

//     return highest;
// }

// Console.WriteLine(BiggestOfThree(3,4,5));

// no 5//

string NoToWords(int a)
{
    switch (a)
    {
        case 0:
            return "zero";
        case 1:
            return "one";
        case 2:
            return "two";
        case 3:
            return "three";
        case 4:
            return "four";
        case 5:
            return "five";
        case 6:
            return "six";
        case 7:
            return "seven";
        case 8:
            return "eight";
        case 9:
            return "nine";
        default:
            return "Invalid number";
    }
}

NoToWords(1);

// // 7

int BiggestOffive(int a, int b, int c, int d, int e)
{
    int highest = a;
    if (b > highest)
    {
        highest = b;
    }

    if (c > highest)
    {
        highest = c;
    }

    if (d > highest)
    {
        highest = d;
    }

    if (e > highest)
    {
        highest = e;
    }

    return highest;
}

Console.WriteLine(BiggestOffive(3, 4, 8, 5, 6));

string UserChoice(string coice, int value)
{
    switch (coice)
    {
        case "int":
            return $"{value + 1}";

        case "double":
            return $"{value + 1}";

        case "string":
            return $"{value}*";

        default:
            return "Invalid";
    }
}

Console.WriteLine(UserChoice("double", 3));

void SubSetEqualsZero(int a, int b, int c, int d, int e)
{
    bool found = false;
    if (a + b == 0) { Console.WriteLine($"{a} + {b} = 0"); found = true; }
    if (a + c == 0) { Console.WriteLine($"{a} + {c} = 0"); found = true; }
    if (a + d == 0) { Console.WriteLine($"{a} + {d} = 0"); found = true; }
    if (a + e == 0) { Console.WriteLine($"{a} + {e} = 0"); found = true; }
    if (b + c == 0) { Console.WriteLine($"{b} + {c} = 0"); found = true; }
    if (b + d == 0) { Console.WriteLine($"{b} + {d} = 0"); found = true; }
    if (b + e == 0) { Console.WriteLine($"{b} + {e} = 0"); found = true; }
    if (c + d == 0) { Console.WriteLine($"{c} + {d} = 0"); found = true; }
    if (c + e == 0) { Console.WriteLine($"{c} + {e} = 0"); found = true; }
    if (d + e == 0) { Console.WriteLine($"{d} + {e} = 0"); found = true; }

    if (a + b + c == 0) { Console.WriteLine($"{a} + {b} + {c} = 0"); found = true; }
    if (a + b + d == 0) { Console.WriteLine($"{a} + {b} + {d} = 0"); found = true; }
    if (a + b + e == 0) { Console.WriteLine($"{a} + {b} + {e} = 0"); found = true; }
    if (a + c + d == 0) { Console.WriteLine($"{a} + {c} + {d} = 0"); found = true; }
    if (a + c + e == 0) { Console.WriteLine($"{a} + {c} + {e} = 0"); found = true; }
    if (a + d + e == 0) { Console.WriteLine($"{a} + {d} + {e} = 0"); found = true; }
    if (b + c + d == 0) { Console.WriteLine($"{b} + {c} + {d} = 0"); found = true; }
    if (b + c + e == 0) { Console.WriteLine($"{b} + {c} + {e} = 0"); found = true; }
    if (b + d + e == 0) { Console.WriteLine($"{b} + {d} + {e} = 0"); found = true; }
    if (c + d + e == 0) { Console.WriteLine($"{c} + {d} + {e} = 0"); found = true; }

    if (a + b + c + d == 0) { Console.WriteLine($"{a} + {b} + {c} + {d} = 0"); found = true; }
    if (a + b + c + e == 0) { Console.WriteLine($"{a} + {b} + {c} + {e} = 0"); found = true; }
    if (a + b + d + e == 0) { Console.WriteLine($"{a} + {b} + {d} + {e} = 0"); found = true; }
    if (a + c + d + e == 0) { Console.WriteLine($"{a} + {c} + {d} + {e} = 0"); found = true; }
    if (b + c + d + e == 0) { Console.WriteLine($"{b} + {c} + {d} + {e} = 0"); found = true; }

    if (a + b + c + d + e == 0)
    {
        Console.WriteLine($"{a} + {b} + {c} + {d} + {e} = 0");
        found = true;
    }

    if (!found)
    {
        Console.WriteLine("No subsets with sum 0");
    }
}

int BonusPoints(int score)
{
    if (score > 1 && score < 10)
    {
        if (score > 0 && score < 4)
        {
            return score * 10;
        }

        else if (score > 3 && score < 7)
        {
            return score * 100;
        }

        else if (score > 6 && score < 10)
        {
            return score * 1000;
        }

        else
        {
            return -1;
        }
    }
    return -1;
}

Console.WriteLine(BonusPoints(4));

