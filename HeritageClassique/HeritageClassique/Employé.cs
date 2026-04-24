using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeritageClassique
{
    internal class Employe : Personne
    {
        public double Salaire { get; set; }

        public Employe(string pNom, DateTime pDateNaissance, double pSalaire) : base(pNom, pDateNaissance)
        {
            Salaire = pSalaire;
        }

    }
}
