using System;
using System.Collections.Generic;
using System.Text;

namespace _26012026Balle
{
    
    public class Calcolatrice
    {
        public double risultato { get; set; }
        public Calcolatrice somma(double d)
        {
            this.risultato = this.risultato + d;
            return this;

        }
        public Calcolatrice differenza(double d)
        {
            this.risultato = this.risultato - d;
            return this;
           

        }
        public Calcolatrice prodotto(double d)
        {
            this.risultato = (double)this.risultato * d;
            return this;

        }
        public Calcolatrice rapporto(double d)
        {
            this.risultato = this.risultato / d;
            return this;

        }
        public Calcolatrice reset()
        {
            this.risultato = 0;
            return this;
        }
        public Calcolatrice risultati()
        {
            this.risultato = risultato;
            return this;
        }
    }
}
