using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vidampark
{
    public class NyeremenyPult
    {
        public string NyeremenyKategoria(int pontszam)
        {
            if (pontszam < 0)
            {
                throw new ArgumentException("A Pontszám nem lehet negatív");
            }
            else if (pontszam <= 50)
            {
                return "Nincs nyeremény";
            }
            else if (pontszam <= 200)
            {
                return "Kicsi plüss";
            }
            else 
            {
                return "Óriás plüss";
            }
            
        }
    }
}
