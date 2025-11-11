namespace Lista_Bok_Easy_v._3
{
    public class Program
    {
        static void Main(string[] args)
        {
            BokLista bokLista = new BokLista();
            bokLista.Start();
        }

    }
}


//Övning 2 – LISTA (List<Bok>)
//🎯 Syfte:
//Träna på att skapa klasser och använda listor för att lagra objekt.

//💻 Uppgift:
//Skapa en konsolapplikation som hanterar en samling böcker.
//Skapa en klass Bok med egenskaper:
//Titel(string)
//Författare(string)
//YearPublished(int)
//Skapa en List<Bok> för att lagra böcker.
//I menyn ska användaren kunna:
//📗 Lägga till en bok (be om titel, författare och årtal).
//📖 Visa alla böcker i samlingen.
//🔍 Söka efter en bok genom titel och visa dess detaljer.
//💡 Tips:
//Använd foreach för att visa alla böcker.
//Använd if och ToLower() för enkel sökning utan att vara känslig för stora/små bokstäver.