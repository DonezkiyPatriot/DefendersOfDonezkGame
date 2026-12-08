using System;
using System.Linq;

public static class Sprites
{
    // ================= СОЛДАТ (11x9) =================
    public static readonly string[] Soldier = {
        @"         -||       ",
        @"          ||       ",
        @"   _____  |\       ",
        @"  /#####\ | \___   ",
        @"  |(o_o)| | |__/   ",
        @"   \___/  | |_     ",
        @" /|[###]|\| |-     ",
        @"  |[###]| /__\     ",
        @"  |=====|          ",
        @"   |   |           ",
        @"  _|   |_          "
    };

    // кадр выстрела (вспышка на стволе)
    public static readonly string[] SoldierFire = {
        @"         ####      ",
        @"          ##       ",
        @"         -||       ",
        @"          ||       ",
        @"   _____  |\       ",
        @"  /#####\ | \___   ",
        @"  |(o_o)| | |__/   ",
        @"   \___/  | |_     ",
        @" /|[###]|\| |-     ",
        @"  |[###]| /__\     ",
        @"  |=====|          ",
        @"   |   |           ",
        @"  _|   |_          "
    };

    // ================= ДРОНЫ =================
    public static readonly string[] DroneSmall = {      // 7x3, разведчик
        @"o-[_]-o",
        @" \_o_/ ",
        @"  ' '  "
    };

    public static readonly string[] Drone = {           // 15x5, квадрокоптер
        @" =@=       =@= ",
        @"   \  ___  /   ",
        @"    \/[o]\/    ",
        @"    /\___/\    ",
        @"   ' '   ' '   "
    };

    public static readonly string[] DroneHeavy = {      // 17x5, тяжёлый гексакоптер
        @"(@)==\_____/==(@)",
        @" ||  [=====]  || ",
        @"(@)==\_[o]_/==(@)",
        @"      \___/      ",
        @"       ' '       "
    };

    public static readonly string[] Kamikaze = {        // 11x5, дрон-камикадзе
        @"\_________/",
        @" \  | |  / ",
        @"  \ | | /  ",
        @"   \_|_/   ",
        @"     v     "
    };

    // ================= РАКЕТЫ (летят вниз) =================
    public static readonly string[] RocketSmall = {     // 3x4
        @"|*|",
        @"|#|",
        @"\#/",
        @" v "
    };

    public static readonly string[] RocketThin = {      // 3x6, реактивный снаряд
        @"\*/",
        @"|#|",
        @"|=|",
        @"|#|",
        @"|#|",
        @" V "
    };

    public static readonly string[] Rocket = {          // 7x7, обычная
        @"  \*/  ",
        @"  |#|  ",
        @"  |=|  ",
        @" /|#|\ ",
        @"/_|#|_\",
        @"  \_/  ",
        @"   v   "
    };

    public static readonly string[] RocketCluster = {   // 7x5, кассетная
        @"\*/ \*/",
        @"|#| |#|",
        @"|#| |#|",
        @"\_/ \_/",
        @" v   v "
    };

    public static readonly string[] RocketBig = {       // 9x9, баллистическая
        @"  \*|*/  ",
        @"   |#|   ",
        @"   |#|   ",
        @"   |=|   ",
        @"  /|#|\  ",
        @" / |#| \ ",
        @"/__|#|__\",
        @"   \_/   ",
        @"    v    "
    };

    // ================= ПУЛИ =================
    public static readonly string[] PlayerBullet = {    // 1x2, вверх
        @"/\",
        @"||"
    };

    public static readonly string[] EnemyBullet = {     // 1x2, вниз
        @"||",
        @"\/"
    };

    // ================= ЗДАНИЯ =================
    public static readonly string[] Cottage = {         // 9x5, коттедж
        @"   /^\   ",
        @"  /___\  ",
        @" |[] []| ",
        @" |  _  | ",
        @" |__|__| "
    };

    public static readonly string[] House = {           // 13x7, частный дом
        @"      ^      ",
        @"     /_\     ",
        @"    /___\    ",
        @"   /_____\   ",
        @"  |[#] [#]|  ",
        @"  |       |  ",
        @"  |__[=]__|  "
    };

    public static readonly string[] Shop = {            // 13x5, магазин
        @" ___________ ",
        @"|  MARKET   |",
        @"|[ ]  _  [ ]|",
        @"|[_]  |  [_]|",
        @"+-----------+"
    };

    public static readonly string[] Khrushchevka = {    // 21x6, пятиэтажка
        @"+-------------------+",
        @"|[#] [ ] [#] [#] [ ]|",
        @"|[ ] [#] [#] [ ] [#]|",
        @"|[#] [#] [ ] [#] [#]|",
        @"|[ ] [#] [ ] [#] [ ]|",
        @"|________[=]________|"
    };

    public static readonly string[] Apartment = {       // 17x7, многоэтажка
        @"+---------------+",
        @"|[#] [ ] [#] [#]|",
        @"|[ ] [#] [#] [ ]|",
        @"|[#] [#] [ ] [#]|",
        @"|[ ] [#] [ ] [#]|",
        @"|[#] [ ] [#] [ ]|",
        @"|_____[===]_____|"
    };

    public static readonly string[] Tower = {           // 10x9, высотка с антенной
        @"    ||    ",
        @"+--------+",
        @"|[] [] []|",
        @"|[] ## []|",
        @"|## [] []|",
        @"|[] [] ##|",
        @"|[] ## []|",
        @"|[] [] []|",
        @"|__[==]__|"
    };

    public static readonly string[] Factory = {         // 17x7, завод с трубами
        @"   ~~       ~~   ",
        @"   ||       ||   ",
        @"   ||       ||   ",
        @"+-/\-/\-/\-/\-/\+",
        @"|[#] [#] [ ] [#]|",
        @"|[ ] [#] [#] [ ]|",
        @"|_____[===]_____|"
    };

    public static readonly string[] Ruins = {           // 13x4, руины
        @"   .  '  .   ",
        @"  |\  /\ /|  ",
        @"_/_\_/\__/_\_",
        @".,;..,;..,;.."
    };

    // ================= НАБОРЫ ДЛЯ СЛУЧАЙНОГО ВЫБОРА =================
    public static readonly string[][] AllDrones =
        { DroneSmall, Drone, DroneHeavy, Kamikaze };

    public static readonly string[][] AllRockets =
        { RocketSmall, RocketThin, Rocket, RocketCluster, RocketBig };

    public static readonly string[][] AllBuildings =
        { Cottage, House, Shop, Khrushchevka, Apartment, Tower, Factory };

    // ================= ПОМОЩНИКИ =================
    public static int Width(string[] s)  => s.Max(l => l.Length);
    public static int Height(string[] s) => s.Length;

    public static void Draw(string[] sprite, int x, int y,
                            ConsoleColor color = ConsoleColor.White)
    {
        Console.ForegroundColor = color;
        for (int i = 0; i < sprite.Length; i++)
        {
            Console.SetCursorPosition(x, y + i);
            Console.Write(sprite[i]);
        }
        Console.ResetColor();
    }

    public static void Erase(string[] sprite, int x, int y)
    {
        string blank = new string(' ', Width(sprite));
        for (int i = 0; i < sprite.Length; i++)
        {
            Console.SetCursorPosition(x, y + i);
            Console.Write(blank);
        }
    }
}