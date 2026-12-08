using System;



public static class Program
{
   public static void Main()
{
    Console.Clear();
    Console.CursorVisible = false;

    Sprites.Draw(Sprites.Soldier, 10, 15, ConsoleColor.Green);
    Sprites.Draw(Sprites.Drone, 10, 3, ConsoleColor.Red);

    Console.ReadKey(true);
}
}       

    


    

