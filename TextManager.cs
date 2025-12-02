using System;
using System.Collections.Generic;

namespace __Övning_5___STACK__Text_och__Ångra__funktion_
{
    public class TextManager
    {
        // Stacken där vi lagrar alla textrader.
        // LIFO = Last In, First Out (sist in, först ut)
        private readonly Stack<string> _textStack = new Stack<string>();

        // Metod för att lägga till text i stacken.
        // Push = lägg överst i stacken.
        public void AddText(string text)
        {
            _textStack.Push(text);
        }

        // Metod för att ångra senaste texten.
        // out används för att skicka tillbaka vilken text som togs bort.
        // true = ångringen lyckades, false = stacken var tom.
        public bool TryUndo(out string removedText)
        {
            if (_textStack.Count == 0) // Finns det något att ångra?
            {
                removedText = null;    // Måste sätta värde på out-variabeln
                return false;          // Ångringen misslyckades
            }

            removedText = _textStack.Pop(); // Pop = ta bort den senaste texten
            return true;                    // Ångringen lyckades
        }

        // Hämtar all text som ligger i stacken.
        // IEnumerable gör att vi kan använda foreach i menyn.
        public IEnumerable<string> GetAllText()
        {
            return _textStack; // Returnerar stacken som går att loopa igenom
        }

        // Egenskap som talar om ifall stacken är tom eller inte.
        public bool IsEmpty => _textStack.Count == 0;
    }
}

//_textStack-Lagrar texten i rätt ordning (LIFO).

//AddText()-Lägger till text med .Push().

//TryUndo()-Tar bort senaste texten med .Pop().

//GetAllText()-Returnerar stacken så menyn kan skriva ut allt.

//IsEmpty-En smidig bool för att slippa skriva _textStack.Count == 0 hela tiden.