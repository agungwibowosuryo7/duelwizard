Wizard wizardA = new Wizard("mak lampir", 5);
Wizard wizardB = new Wizard("nirmala", 10);

Console.WriteLine("permainan di mulai...\n");
Console.WriteLine("statistik awal");
wizardA.showstats();
wizardB.showstats();

wizardA.attack(wizardB);
wizardB.attack(wizardA);
wizardA.attack(wizardB);

Console.WriteLine("permainan selesai...\n");
Console.WriteLine("statistik akhir");
wizardA.showstats();
wizardB.showstats();

public class Wizard
{
    //deklarasi field
    public string Name;
    public int Energy;
    public int Damage;

    //constructor
    public Wizard(string name, int damage)
    {
        Name = name;
        Energy = 100;
        Damage = damage;
    }

    //deklarasi method
    public void showstats()
    {
        Console.WriteLine($"name: {Name}");
        Console.WriteLine($"energy: {Energy}\n");
    }

    public void attack(Wizard enemyobj)
    {
        enemyobj.Energy -= Damage;
        Console.WriteLine($"{Name} menyerang {enemyobj.Name}");  
        Console.WriteLine($"sisa energi {enemyobj.Name} : {enemyobj.Energy}");
    }
}
