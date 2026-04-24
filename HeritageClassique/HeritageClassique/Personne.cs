using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeritageClassique
{
    internal class Personne
    {
        private DateTime m_dateNaissance;
        private string m_nom;

        public DateTime DateNaissance {  get { return m_dateNaissance; }set { m_dateNaissance = value; } }

        public string Nom { get { return m_nom; } set { m_nom = value; } }

        public Personne(string nom, DateTime pDateNaissance)
        {
            m_nom = nom;
            m_dateNaissance = pDateNaissance;
        }
    }
}
