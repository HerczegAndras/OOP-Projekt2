using System;
using System.Collections.Generic;

using System.Text;

namespace OOP_Projekt.Model
{
    internal class Karakter
    {
        public string nev;
        public int eletero;
        public int szint;
        public string tapasztalat;
       

        public Karakter(string nev, int eletero, int szint, string tapasztalat)
        {
            this.nev = nev;
            this.eletero = eletero;
            this.szint = szint;
            this.tapasztalat = tapasztalat;
        }
        public class Harcos : Karakter
        {
            int pajzs;
            int duh;
            public Harcos(string nev, int eletero, int szint, string tapasztalat)
                : base(nev, eletero, szint, tapasztalat)
            {
                this.pajzs = 10;
                this.duh = 4;
              
            }
            public void Tamadas()
            {
                Console.WriteLine($"A pajzsal kivédek mindent {pajzs}");
            }
           
           
        }
        public class Varazslo : Karakter
        {
            int mana;
            string spellek;
            public Varazslo(string nev, int eletero, int szint, string tapasztalat)
                : base(nev, eletero, szint, tapasztalat)
            {
                this.mana = 10;
                this.spellek = "Tűzlabda,Böfögés";
            }
            public void Tamadas()
            {
                Console.WriteLine($"A képességeim: {spellek}");
            }
        }
        public class Valkur : Karakter
        {
            int loelet;
            public Valkur(string nev, int eletero, int szint, string tapasztalat)
                : base(nev, eletero, szint, tapasztalat)
            {
                this.loelet = 10;
               
            }
            public void Tamadas()
            {
                Console.WriteLine($"A lovam a mindenem,élete: {loelet}");
            }
        }
        
        public class Felszereles
        {
            string nev;
            int vedekezes;
            int tartossag;
            public Felszereles(string nev, int vedekezes, int tartossag)
            {
                this.nev = nev;
                this.vedekezes = vedekezes;
                this.tartossag = tartossag;
            }
        }
        public class Szorny 
        {
            string tipus;
          
            int sebzes;
            int jutalom;
            public Szorny(string tipus, int sebzes, int jutalom)
            {
                this.tipus = tipus;
                this.sebzes = sebzes;
                this.jutalom = jutalom;
                
            }
            public void Tamadas(Karakter karakter)
            {
                Console.WriteLine("Véged van");
                karakter.eletero -= sebzes;
            }
            
        }


    }
}
