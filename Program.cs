using BarOO;

Bill bill = new Bill();

Console.Write("Sexo: ");
char sexo = char.Parse(Console.ReadLine());
bill.gender = sexo;
Console.Write("Quantidade de cerveja: ");
int beer = int.Parse(Console.ReadLine());
Console.Write("Quantidade de refrigerante: ");
int softDrink = int.Parse(Console.ReadLine());
Console.Write("Quantidade de espetinhos: ");
int barbecue = int.Parse(Console.ReadLine());
double feeding = bill.Feeding(beer,softDrink,barbecue);
double cover = bill.Cover(feeding);
double ticket = bill.Ticket();
double total = bill.Total(cover, feeding);
Console.WriteLine();
Console.WriteLine("RELATÓRIO: ");
Console.WriteLine("CONSUMO: " + feeding);
if(cover == 0.00)
{
    Console.WriteLine("ISENTO DE COUVERT");
}
else
{
    Console.WriteLine("COUVERT: " + cover);
}
Console.WriteLine("INGRESSO: " + ticket);
Console.WriteLine("VALOR A PAGAR: R$ " + total);
