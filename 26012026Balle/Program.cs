// See https://aka.ms/new-console-template for more information
using _26012026Balle;
void Main()
{
    Calcolatrice calc = new Calcolatrice();
    calc = calc.somma(10).prodotto(2).differenza(3).rapporto(9);
    Console.WriteLine($"risultato: {calc.risultato}");
    calc.risultati();
    Console.WriteLine($"risultato: {calc.risultato}");
    calc.reset();
    Console.WriteLine($"risultato: {calc.risultato}");

}
Main();