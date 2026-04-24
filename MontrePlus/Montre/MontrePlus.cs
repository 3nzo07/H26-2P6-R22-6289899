using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationMontre
{
    internal class MontrePlus : Montre
    {
       public bool Mode24Heures { get; set; }

        public MontrePlus(int pHeures, int pMinutes, int pSecondes, bool pMode24Heures) : base(pHeures,pMinutes,pSecondes)
        {
            Mode24Heures = pMode24Heures;
        }
    }
}
