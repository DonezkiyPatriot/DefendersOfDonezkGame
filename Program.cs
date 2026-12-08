using System;


public static class Program
{
    public static void Main()
    {
 

  TitleScreen.Show();
  TitleScreen.Greeting();


        // Hier kommt später das eigentliche Spiel
        Console.Clear();
        Console.WriteLine("Игра началась!");
        Console.ReadKey(true);
    
}       
}
    


    public static class TitleScreen
{
    // Массивы Defender, Of, Donezk остаются без изменений



    static readonly string[] Defender = {
        @" ____  _____ _____ _____ _   _ ____  _____ ____  ",
        @"|  _ \| ____|  ___| ____| \ | |  _ \| ____|  _ \ ",
        @"| | | |  _| | |_  |  _| |  \| | | | |  _| | |_) |",
        @"| |_| | |___|  _| | |___| |\  | |_| | |___|  _ < ",
        @"|____/|_____|_|   |_____|_| \_|____/|_____|_| \_\"
    };

    static readonly string[] Of = {
        @"  ___  _____ ",
        @" / _ \|  ___|",
        @"| | | | |_   ",
        @"| |_| |  _|  ",
        @" \___/|_|    "
    };

    static readonly string[] Donezk = {
        @" ____   ___  _   _ _____ _____ _  __",
        @"|  _ \ / _ \| \ | | ____|__  /| |/ /",
        @"| | | | | | |  \| |  _|   / / | ' / ",
        @"| |_| | |_| | |\  | |___ / /_ | . \ ",
        @"|____/ \___/|_| \_|_____/____||_|\_\"
    };


    public static void Show()
    {
        Console.Clear();
        Console.CursorVisible = false;

        Print(Defender, 2, 1, ConsoleColor.White);
        Print(Of, 20, 7, ConsoleColor.Blue);
        Print(Donezk, 8, 13, ConsoleColor.Red);
        Print(new[] { "Press any key to start..." }, 10, 20, ConsoleColor.DarkGray);

     


        Console.ResetColor();
        Console.ReadKey(true);
    }

 public static void Greeting()
{
    Console.Clear(); // убираем заголовок

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("=====================================");
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("  Herzlich willkommen zu unserem Spiel");
    Console.WriteLine("        „Defender Of Donezk“");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("=====================================");

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("Das Spiel wird von den Donezk-Bären");
    Console.WriteLine("mit Hilfe von Odessa-Nationalist entwickelt :)");

    Console.ResetColor(); // возвращаем обычный цвет
    Console.WriteLine();
    Console.WriteLine("Drücke eine beliebige Taste...");
    Console.ReadKey(true); // ждём, чтобы текст можно было прочитать
}

static void Print(string[] lines, int x, int y, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        for (int i = 0; i < lines.Length; i++)
        {
            Console.SetCursorPosition(x, y + i);
            Console.Write(lines[i]);
        }
    }
}