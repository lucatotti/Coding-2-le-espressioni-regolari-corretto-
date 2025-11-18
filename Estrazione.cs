using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Estrazione
    {
        private string studenti = "";   // contiene TUTTI i nomi

        public void AggiungiStudente(string nome, string cognome)
        {
            studenti += nome + " " + cognome + "|";   // unico contenitore
        }

        // FILTRO con 3 priorità (SOLO string / int / bool)
        public string Filtra(string input)
        {
            string risultato = "";
            string patternAtomo = Regex.Escape(input);

            // 1️ PRIORITÀ 1 — sottostringa esatta
            MatchCollection m1 = Regex.Matches(studenti, @"([^|]+)", RegexOptions.IgnoreCase);
            foreach (Match m in m1)
            {
                string nome = m.Value.Replace(" ", "").ToLower();
                if (Regex.IsMatch(nome, patternAtomo))
                    risultato += m.Value + "|";
            }

            if (risultato != "")
                return risultato;

            // 2️ PRIORITÀ 2 — gruppo di caratteri
            MatchCollection m2 = Regex.Matches(studenti, @"([^|]+)", RegexOptions.IgnoreCase);
            foreach (Match m in m2)
            {
                string nome = m.Value.Replace(" ", "");
                if (Regex.IsMatch(nome, input, RegexOptions.IgnoreCase))
                    risultato += m.Value + "|";
            }

            if (risultato != "")
                return risultato;

            // 3️ PRIORITÀ 3 — range min–max
            char min = MinChar(input);
            char max = MaxChar(input);

            string patternRange =
                "[" + min + "-" + max + char.ToUpper(min) + "-" + char.ToUpper(max) + " ]";

            MatchCollection m3 = Regex.Matches(studenti, @"([^|]+)");
            foreach (Match m in m3)
            {
                if (Regex.IsMatch(m.Value, patternRange))
                    risultato += m.Value + "|";
            }

            return risultato;
        }

        // Funzioni per trovare min/max senza liste/array
        private char MinChar(string s)
        {
            char min = s[0];
            int i = 1;
            while (i < s.Length)
            {
                if (char.ToLower(s[i]) < char.ToLower(min))
                    min = s[i];
                i++;
            }
            return min;
        }

        private char MaxChar(string s)
        {
            char max = s[0];
            int i = 1;
            while (i < s.Length)
            {
                if (char.ToLower(s[i]) > char.ToLower(max))
                    max = s[i];
                i++;
            }
            return max;
        }

        // Estrai massimo 3 studenti da una stringa con |
        public string EstraiTre(string filtrati)
        {
            if (filtrati == "")
                return "";

            Random rnd = new Random();
            string risultato = "";

            int estratti = 0;

            while (estratti < 3)
            {
                MatchCollection m = Regex.Matches(filtrati, @"([^|]+)");
                int tot = m.Count;

                if (estratti >= tot) break;

                int index = rnd.Next(tot);
                string nome = m[index].Value;

                if (!risultato.Contains(nome))
                {
                    risultato += nome + "|";
                    estratti++;
                }

                if (tot <= 3) break; // niente random se <=3
            }

            return risultato;
        }
    }
}
