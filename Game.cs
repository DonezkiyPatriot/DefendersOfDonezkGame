using System;
using System.Collections.Generic;
using System.Threading;

public static class Game
{
    // Horizontale Position des Soldaten (Spalte in der Konsole).
    // Ändert sich, wenn der Spieler die Pfeiltasten drückt.
    static int playerX = 40;

    // Vertikale Position des Soldaten (Zeile in der Konsole).
    // Der Soldat bleibt immer unten, deshalb ist der Wert konstant.
    static readonly int playerY = 22;

    // Liste aller Kugeln, die gerade fliegen.
    // Jede Kugel ist ein Paar aus Spalte (x) und Zeile (y).
    static readonly List<(int x, int y)> bullets = new List<(int x, int y)>();

    public static void Run()
    {
        Console.Clear();            // Bildschirm leeren
        Console.CursorVisible = false; // Blinkenden Cursor ausblenden
        bool running = true;        // Solange true, läuft das Spiel

        // ===== Spielschleife (Game Loop) =====
        // Ein Durchlauf = ein Bild (Frame): Eingabe -> Update -> Zeichnen
        while (running)
        {
            // ----- 1. Eingabe -----
            // KeyAvailable prüft, ob eine Taste gedrückt wurde,
            // ohne das Spiel anzuhalten (anders als ReadKey allein).
            while (Console.KeyAvailable)
            {
                // true = Taste nicht auf dem Bildschirm anzeigen
                var key = Console.ReadKey(true).Key;

                // Nach links bewegen (nicht über den linken Rand hinaus)
                if (key == ConsoleKey.LeftArrow && playerX > 1) playerX--;

                // Nach rechts bewegen (nicht über den rechten Rand hinaus)
                if (key == ConsoleKey.RightArrow && playerX < 78) playerX++;

                // Leertaste: neue Kugel direkt über dem Soldaten erzeugen
                if (key == ConsoleKey.Spacebar) bullets.Add((playerX, playerY - 1));

                // Escape beendet das Spiel
                if (key == ConsoleKey.Escape) running = false;
            }

            // ----- 2. Update (Spiellogik) -----
            // Wir gehen die Liste von hinten nach vorne durch, damit das
            // Entfernen eines Elements die noch nicht bearbeiteten nicht verschiebt.
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                // Kugel ist ein Tupel (Werttyp) -> wir arbeiten mit einer Kopie
                var b = bullets[i];

                // y wird kleiner = Kugel fliegt nach oben
                // (in der Konsole liegt (0,0) oben links)
                b.y--;

                if (b.y < 0)
                    bullets.RemoveAt(i); // Kugel hat den oberen Rand verlassen
                else
                    bullets[i] = b;      // geänderte Kopie zurück in die Liste schreiben
            }

            // ----- 3. Zeichnen -----
            Console.Clear(); // Alles löschen und neu zeichnen (kann flackern)

            // Alle Kugeln an ihrer aktuellen Position zeichnen
            foreach (var b in bullets)
            {
                Console.SetCursorPosition(b.x, b.y);
                Console.Write("|");
            }

            // Den Soldaten zeichnen
            Console.SetCursorPosition(playerX, playerY);
            Console.Write("A");

            // 50 ms Pause = ca. 20 Bilder pro Sekunde.
            // Ohne Pause wäre das Spiel viel zu schnell.
            Thread.Sleep(50);
        }
    }
}