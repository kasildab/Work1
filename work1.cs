using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace DetyraParser
{
    // Ruajtja e variablave
    class Context
    {
        public Dictionary<string, int> Variabla = new Dictionary<string, int>();
    }

    // Klasa bazë për komandat
    abstract class Instruction
    {
        public abstract void Exec(Context c);
    }

    // Afisho x;
    class PrintInstruction : Instruction
    {
        private string emri;

        public PrintInstruction(string emri)
        {
            this.emri = emri;
        }

        public override void Exec(Context c)
        {
            if (c.Variabla.ContainsKey(emri))
                Console.WriteLine(c.Variabla[emri]);
            else
                Console.WriteLine("Gabim: variabla " + emri + " nuk ekziston.");
        }
    }

    // Lexo x;
    class ReadInstruction : Instruction
    {
        private string emri;

        public ReadInstruction(string emri)
        {
            this.emri = emri;
        }

        public override void Exec(Context c)
{
    Console.Write(emri + " = ");

    if (int.TryParse(Console.ReadLine(), out int vlera))
    {
        c.Variabla[emri] = vlera;
    }
    else
    {
        Console.WriteLine("Gabim: input jo numerik.");
    }
}
    }

    // x = shprehje;
    class AssignInstruction : Instruction
    {
        private string anaMajte;
        private string shprehja;

        public AssignInstruction(string anaMajte, string shprehja)
        {
            this.anaMajte = anaMajte;
            this.shprehja = shprehja.Replace(" ", "");
        }

        public override void Exec(Context c)
        {
            try
            {
                c.Variabla[anaMajte] = Llogarit(shprehja, c);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Gabim te " + anaMajte + ": " + ex.Message);
            }
        }

        private int Llogarit(string s, Context c)
        {
            // Zgjidh fillimisht kllapat
            while (s.Contains("("))
            {
                int hapur = s.LastIndexOf('(');
                int mbyllur = s.IndexOf(')', hapur);

                if (mbyllur == -1)
                    throw new Exception("Kllapat nuk jane te sakta.");

                string brenda = s.Substring(hapur + 1, mbyllur - hapur - 1);
                int rezultatBrenda = Llogarit(brenda, c);

                s = s.Substring(0, hapur) + rezultatBrenda + s.Substring(mbyllur + 1);
            }

            // Ndaje ne pjese: numra, variabla, operatore
            MatchCollection pjese = Regex.Matches(s, @"(\d+|[a-zA-Z]\w*|[\+\-\*/])");
            List<string> lista = new List<string>();

            foreach (Match m in pjese)
                lista.Add(m.Value);

            if (lista.Count == 0)
                throw new Exception("Shprehje e pavlefshme.");

            // Fillimisht * dhe /
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i] == "*" || lista[i] == "/")
                {
                    int majtas = MerrVleren(lista[i - 1], c);
                    int djathtas = MerrVleren(lista[i + 1], c);

                    int rezultat;
                    if (lista[i] == "*")
                        rezultat = majtas * djathtas;
                    else
                    {
                        if (djathtas == 0)
                            throw new Exception("Pjestim me zero.");
                        rezultat = majtas / djathtas;
                    }

                    lista[i - 1] = rezultat.ToString();
                    lista.RemoveAt(i);
                    lista.RemoveAt(i);
                    i--;
                }
            }

            // Pastaj + dhe -
            int fundi = MerrVleren(lista[0], c);

            for (int i = 1; i < lista.Count; i += 2)
            {
                int tjeter = MerrVleren(lista[i + 1], c);

                if (lista[i] == "+")
                    fundi += tjeter;
                else if (lista[i] == "-")
                    fundi -= tjeter;
                else
                    throw new Exception("Operator i pavlefshem.");
            }

            return fundi;
        }

        private int MerrVleren(string s, Context c)
        {
            if (int.TryParse(s, out int nr))
                return nr;

            if (c.Variabla.ContainsKey(s))
                return c.Variabla[s];

            throw new Exception("Variabla " + s + " nuk ekziston.");
        }
    }

    // Parser minimal: nje rresht -> nje komande
    class Parser
    {
        public static Instruction? ParseLine(string rreshti)
        {
            rreshti = rreshti.Trim();

            if (rreshti.EndsWith(";"))
                rreshti = rreshti.Substring(0, rreshti.Length - 1);

            if (string.IsNullOrWhiteSpace(rreshti))
                return null;

            if (rreshti.StartsWith("Afisho"))
            {
                string pjesa = rreshti.Substring(6).Trim();
                return new PrintInstruction(pjesa);
            }

            if (rreshti.StartsWith("Lexo"))
            {
                string pjesa = rreshti.Substring(4).Trim();
                return new ReadInstruction(pjesa);
            }

            if (rreshti.Contains("="))
            {
                string[] p = rreshti.Split('=');
                string majtas = p[0].Trim();
                string djathtas = p[1].Trim();

                return new AssignInstruction(majtas, djathtas);
            }

            return null;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string emriFile = "input.gg";

            if (!File.Exists(emriFile))
            {
                Console.WriteLine("File " + emriFile + " nuk u gjet.");
                return;
            }

            Context c = new Context();

            Console.WriteLine("--- Filloi ekzekutimi ---");

            foreach (string rreshti in File.ReadLines(emriFile))
            {
                if (string.IsNullOrWhiteSpace(rreshti))
                    continue;

                if (rreshti.Trim().StartsWith("//"))
                    continue;

                Instruction? komanda = Parser.ParseLine(rreshti);

                if (komanda != null)
                    komanda.Exec(c);
            }

            Console.WriteLine("--- Mbaroi ekzekutimi ---");
        }
    }
}
