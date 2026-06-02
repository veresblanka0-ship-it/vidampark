using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vidampark.Unit.Tests
{
    public class VidamparkTest
    {
        [Theory]
        [InlineData(5, false, 0)]
        [InlineData(5, true, 0)]
        [InlineData(10, false, 3000)]
        [InlineData(10, true, 4000)]
        [InlineData(25, false, 5000)]
        [InlineData(25, true, 6000)]
        public void JegyArSzamitas_HelyesAratAd(int eletkor, bool hetvege, int vartAr)



        {
            var kassza = new JegyKassza();

            int eredmeny = kassza.JegySzamitas(eletkor, hetvege);

            Assert.Equal(vartAr, eredmeny);
        }
        [Theory]
        [InlineData(-1)]
       
        public void JegyArSzamitas_NegativEletkor_ExceptiontDob(int eletkor)
        {
            var kassza = new JegyKassza();

            Assert.Throws<ArgumentException>(
                () => kassza.JegySzamitas(eletkor, false));
        }

        //nyeremeny

        [Theory]
        [InlineData(25, "Nincs nyeremény")]
        [InlineData(105, "Kicsi plüss")]
        [InlineData(205, "Óriás plüss")]

        public void NyeremenyKat(int pontszam, string vartEredmeny)
        {
            var pult = new NyeremenyPult();
            string eredmeny = pult.NyeremenyKategoria(pontszam);
            Assert.Equal(vartEredmeny, eredmeny);
        }


        [Theory]
        [InlineData(-1)]

        public void Nyeremeny_ExceptiontDob(int pontszam)
        {
            var pult = new NyeremenyPult();

            Assert.Throws<ArgumentException>(
                () => pult.NyeremenyKategoria(pontszam));
        }


        //biztonsagi

        [Theory]

        [InlineData(150, "Hullamvasut", true)]
        [InlineData(130, "Dodgem", true)]
        [InlineData(110, "Hullamvasut", false)]
        [InlineData(100, "Dodgem", false)]
        [InlineData(100, "Mas", false)]

        public void FelulhetE_HelyesEredmenytAd(int magassag, string jatekNev, bool vart)
        {
            var ellenor = new BiztonsagiEllenor();

            bool eredmeny = ellenor.FelulhetE(magassag, jatekNev);

            Assert.Equal(vart, eredmeny);
        }

        [Theory]
        [InlineData(-50)]
        [InlineData(0)]
        public void Minuszos_ExceptiontDob(int magassag)
        {
            var ellenor = new BiztonsagiEllenor();

            Assert.Throws<ArgumentException>(
                () => ellenor.FelulhetE(magassag, "Hullamvasut"));
        }
    }
}
