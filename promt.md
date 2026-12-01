Ich entwickle ein Space-Invaders-Spiel im Terminal mit C#.

Konzept: Es gibt die Stadt Donetz, und ein Soldat beschützt sie mit Waffen. Gegner greifen von oben an (Drohnen, Bomber, ein Boss).

Erstelle mir ASCII-Sprites, die ich direkt in meinen Code einfügen kann.

Anforderungen:
- Ausgabe als C#-Klasse "Sprites" mit "public static readonly string[]" für jedes Sprite
- Verbatim-Strings (@"...") verwenden, damit Backslashes funktionieren
- Alle Zeilen eines Sprites müssen exakt gleich breit sein (mit Leerzeichen auffüllen)
- Nur einfache ASCII-Zeichen, keine Unicode- oder Sonderzeichen

Sprites, die ich brauche:
1. Soldat (Spieler), ca. 5 breit, 3 Zeilen hoch, mit Waffe
2. Gegner: Drohne (5x3), Bomber (7x2), Boss (ca. 11x4)
3. Projektile als char: Spielerkugel, Gegnerbombe, Rakete
4. Explosion (5x3)
5. Stadt-Skyline Donetz als Hintergrund (ca. 60 breit, 6 Zeilen) und ein einzelnes Haus (zerstörbar)
6. Barrikade/Deckung (9x3)
7. Titel-Schriftzug "DONETZ" in ASCII-Art

Zusätzlich:
- Eine kleine Methode Draw(string[] sprite, int x, int y), die ein Sprite mit Console.SetCursorPosition zeichnet
- Wenn möglich je 2 Animationsframes für Soldat (schießt / schießt nicht) und Drohne (Flügel auf / zu)

Antworte auf Deutsch und gib nur den Code mit kurzen Kommentaren aus.