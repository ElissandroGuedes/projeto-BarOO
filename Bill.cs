

namespace BarOO
{
    internal class Bill
    {
        public char gender;
        public int beer = 5;
        public int barbecue = 7;
        public int softDrink = 3;

        public double Cover(double feeding)
        {
            if (feeding > 30)
            {
                return 0.00;
            }

            return 4.00;
        }

        public double Feeding(int qtdeBeer,int qtdeSoftDrink, int qtdeBarbecue)
        {
            return beer * qtdeBeer + softDrink * qtdeSoftDrink + barbecue * qtdeBarbecue;
        }

        public double Ticket()
        {
           if (gender == 'M')
           {
                return 10.00;
           }
           else
           {
                return 8.00;
            }

        }
            

        public double Total(double cover, double feeding)
        {
            return cover + feeding + Ticket();
        }
    }
}
