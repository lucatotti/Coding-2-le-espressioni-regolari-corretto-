using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Estrazione e = new Estrazione();

            e.AggiungiStudente("Luca", "Ciaone");
            e.AggiungiStudente("Matteo", "ParmiCiaoli");
            e.AggiungiStudente("Claudio", "Rossi");
            e.AggiungiStudente("Luigi", "Macioni");
            e.AggiungiStudente("Gino", "Ricci");
            e.AggiungiStudente("Gino", "Belli");
            e.AggiungiStudente("Marco", "Conti");
            e.AggiungiStudente("Andrea", "Paolo");
            e.AggiungiStudente("Anna", "Mori");

            Console.Write("Inserisci stringa filtro: ");
            string input = Console.ReadLine();

            string filtrati = e.Filtra(input);

            Console.WriteLine("Studenti filtrati:");
            foreach (var s in filtrati.Split('|'))
                if (s != "") Console.WriteLine(" - " + s);

            string estratti = e.EstraiTre(filtrati);

            Console.WriteLine("Studenti estratti:");
            foreach (var s in estratti.Split('|'))
                if (s != "") Console.WriteLine(" 👉 " + s);
            Console.ReadKey();

        }
    }
}
