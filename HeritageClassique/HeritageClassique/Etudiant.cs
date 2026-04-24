using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeritageClassique
{
    internal class Etudiant : Personne
    {
        public int Matricule {get; set;}

        public Etudiant(string pNom, DateTime pDateNaissance, int pMatricule) : base(pNom, pDateNaissance)
        {
            Matricule = pMatricule;
        }
    }
}
