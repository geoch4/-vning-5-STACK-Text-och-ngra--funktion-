using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace __Övning_5___STACK__Text_och__Ångra__funktion_//STACK-LOGIKEN
{
    public class UNDO_menu //hanterar presentationen(UI-delen)
    {
        private readonly TextManager _textManager;// Referens till logik-klassen (TextManager)
        private bool isRunning = true;  // Styr om menyn ska fortsätta eller avslutas

        public UNDO_menu(TextManager textManager)// Konstruktor – vi tar emot TextManager från Program.cs
        {
            _textManager = textManager;
        }
        // Startar menyloopen
        public void Start()
        {
            while (isRunning)
            {
                Console.Clear(); // Rensa skärmen så menyn ser ren ut
                ShowMenu();      // Visa menyvalen

                Console.Write("\nVälj ett alternativ: ");
                string choice = Console.ReadLine(); // Läs in vad användaren valde

                switch (choice)
                {
                    case "1":
                        AddText();
                        break;

                    case "2":
                        UndoLast();
                        break;

                    case "3":
                        ShowCurrentText();
                        break;

                    case "0":
                        isRunning = false; // Avslutar loopen
                        break;

                    default:
                        Console.WriteLine("Felaktigt val. Tryck valfri tangent för att fortsätta...");
                        Console.ReadKey();
                        break;
                }
            }
        }
        // Visar menyvalen på skärmen
        private void ShowMenu()
        {
            Console.WriteLine(" TEXT UNDO – STACK SYSTEM");
            Console.WriteLine("1. Lägg till text");
            Console.WriteLine("2. Ångra senaste text");
            Console.WriteLine("3. Visa all text");
            Console.WriteLine("0. Avsluta");
        }
        // Alternativ 1: lägg till text
        private void AddText()
        {
            Console.Write("Skriv in text: ");
            string input = Console.ReadLine(); // Läs användarens text

            _textManager.AddText(input); // Skicka vidare till logik-klassen

            Console.WriteLine("Text sparad. Tryck valfri tangent...");
            Console.ReadKey();
        }
        // Alternativ 2: ångra senaste texten
        private void UndoLast()
        {
            // Försöker ångra via TextManager
            if (_textManager.TryUndo(out string removedText))
            {
                Console.WriteLine($"Ångrade: {removedText}");
            }
            else
            {
                Console.WriteLine("Det finns ingen text att ångra.");
            }

            Console.WriteLine("\nNuvarande text:");
            ShowCurrentText(noPause: true); // Visa text direkt efter ångra

            Console.WriteLine("\nTryck valfri tangent...");
            Console.ReadKey();
        }
        // Alternativ 3: visa all text i stacken
        private void ShowCurrentText(bool noPause = false)
        {
            Console.WriteLine("\n--- NUVARANDE TEXT ---");

            if (_textManager.IsEmpty)
            {
                Console.WriteLine("(Ingen text ännu)");
            }
            else
            {
                // Loopar genom stacken (senaste texten visas först)
                foreach (var line in _textManager.GetAllText())
                {
                    Console.WriteLine(line);
                }
                Console.WriteLine("\nTryck valfri tangent för att gå tillbaka till menyn...");
                Console.ReadKey(); // Väntar tills användaren trycker något
            }

        }
    }
}


