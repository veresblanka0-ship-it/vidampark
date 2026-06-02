using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vidampark
{
    public class JegyKassza
    {
        public int JegySzamitas(int eletkor, bool hetvege)
        {
            int osszeg = 0;
            if( eletkor < 0)
            {
                throw new ArgumentException("Az életkor nem lehet minuszos");
            }
            else if (eletkor <= 6)
            {
                osszeg =  0;
            }
            else if (eletkor <= 18)
            {
                osszeg = 3000;
            }
            else if (eletkor  > 18)
            {
                osszeg = 5000;
            }
            if (eletkor > 6 && hetvege == true)
            {
                osszeg += 1000;
            }
            return osszeg;

        }
    }
}
