using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vidampark
{
    public class BiztonsagiEllenor
    {
         public bool FelulhetE(int magassagcm, string jatekNev)
        {
            if (magassagcm <= 0)
            {
                throw new ArgumentException("A magasság nem lehet 0 vagy negatív");
            }
            else if (jatekNev == "Hullamvasut")
            {
                if (magassagcm <140)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            else if (jatekNev == "Dodgem")
            {
                if (magassagcm < 120)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            return false;
        }
    }
}
