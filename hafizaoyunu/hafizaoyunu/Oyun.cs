using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hafizaoyunu
{
    
    public class Oyun
    {

        public List<int> resimnum;
        public List<int> resimnum2;

        
        Random rnd = new Random();
        public Oyun()
        {
            resimnum = new List<int>();
            resimnum2 = new List<int>();
        }
        public void resimSirasi()
        {

            for (int i = 0; i < 20; i++)
            {
                int sayi1 = rnd.Next(1, 21);
                if (!resimnum.Contains(sayi1))
                {
                    resimnum.Add(sayi1);
                }
                else
                {
                    i--;
                }
                    
            }
            for (int i = 0; i < 20; i++)
            {
                int sayi2 = rnd.Next(1, 21);
                if (!resimnum2.Contains(sayi2))
                {
                    resimnum2.Add(sayi2);
                }
                else
                {
                    i--;
                }
                    
            }
            resimnum.AddRange(resimnum2);

        }


    }
}
