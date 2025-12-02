namespace __Övning_5___STACK__Text_och__Ångra__funktion_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, People!");

            // Skapa TextManager (logikdelen)
            TextManager textManager = new TextManager();

            // Skapa menyn och skicka in logiken
            UNDO_menu menu = new UNDO_menu(textManager);

            // Starta menyn
            menu.Start();
        }
    }
}

//TextManager = “hjärnan” som håller koll på stacken.

//UNDO-menu = “ansiktet” som pratar med användaren.

//Program.Main gör inget mer än att koppla ihop dem och starta.





////📝 Övning 5 – STACK (Text och “Ångra”-funktion)
//🎯 Syfte:
//Förstå LIFO-principen (Last In, First Out) med Stack<string>.

//💻 Uppgift:
//Skapa en konsolapplikation som lagrar textinmatningar med en “ångra”-funktion.
//I menyn ska användaren kunna:
//✏️ Lägga till text (Push)
//↩️ Ångra senaste inmatningen (Pop)
//👁️ Visa aktuell text (allt som finns i stacken)

//💡 Tips:
//Skriv ut stacken med foreach för att se ordningen.
//Efter en “ångra”-åtgärd, visa hur texten ser ut nu.