public abstract class KontoBankowe
{
    public string NumerKonta { protected set; get; }
    public string Wlasciciel { protected set; get; }
    public decimal Saldo { protected set; get; }
    public KontoBankowe(string numerKonta, string wlasciciel,decimal saldo)
    {
        NumerKonta = numerKonta;
        Wlasciciel = wlasciciel;
        Saldo = saldo;
    }
    public void Wplac(decimal kwota)
    {
        if( kwota >= 0)
        {
            Saldo += kwota;
        }
    }
    public virtual void Wyplac(decimal kwota)
    {
        if (kwota<=Saldo)
        {
            Saldo -= kwota;
        }
    }
    public abstract decimal ObliczOprocentowanie();
    public virtual void WyswietlIformacje()
    {
        Console.WriteLine("Numer konta: " + NumerKonta);
        Console.WriteLine("Właściciel konta: " + Wlasciciel);
        Console.WriteLine("Saldo: " + Saldo);
    }
}

public class KontoOszczednosciowe:KontoBankowe
{
    public KontoOszczednosciowe(string numerKonta, string wlasciciel, decimal saldo):base(numerKonta,wlasciciel,saldo)
    {   }
    public override decimal ObliczOprocentowanie()
    {
        return Saldo *5/100;
    }
}
public class KontoStudenckie : KontoBankowe
{
    public KontoStudenckie(string numerKonta, string wlasciciel, decimal saldo) : base(numerKonta, wlasciciel,saldo)
    { }
    public override decimal ObliczOprocentowanie()
    {
        return Saldo * 2 / 100;
    }
}
public class KontoFirmowe : KontoBankowe
{
    public KontoFirmowe(string numerKonta, string wlasciciel,decimal saldo) : base(numerKonta, wlasciciel,saldo)
    { }
    public override decimal ObliczOprocentowanie()
    {
        return 0;
    }
    public override void Wyplac(decimal kwota)
    {
        if (kwota <= Saldo)
        {
            Saldo -= kwota;
            Saldo -= 2;
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var lista = new List<KontoBankowe>
        {
            new KontoOszczednosciowe("12121212121212121212121212","właściciel konta oszczędnościowego",3000),
            new KontoStudenckie("13131313131313131313131313","właściciel konta studenckiego",4000),
            new KontoFirmowe("14141414141414141414141414","właściciel konta firmowego",15000)
        };

        foreach(KontoBankowe konto in lista)
        {
            konto.WyswietlIformacje();
            konto.Wplac(1000);
            Console.WriteLine("Oprocentowanie: " + konto.ObliczOprocentowanie());
            Console.WriteLine("Saldo konta po wpłacie: "+konto.Saldo);
            Console.WriteLine("");
        }

        lista[2].Wyplac(500);
        Console.WriteLine("Saldo konta firmowego po wypłacie: " + lista[2].Saldo);
    }
}