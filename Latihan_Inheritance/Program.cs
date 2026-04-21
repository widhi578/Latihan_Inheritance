using System;

class Character
{
    public string Nama { get; set; }
    public int HP { get; set; }
    public int Attack { get; set; }

    public Character(string nama, int hp, int attack)
    {
        Nama = nama;
        HP = hp;
        Attack = attack;
    }

    public virtual void TampilkanInfo()
    {
        Console.WriteLine($"Nama: {Nama}");
        Console.WriteLine($"HP: {HP}");
        Console.WriteLine($"Attack: {Attack}");
    }
}

class Warrior : Character
{
    public string Skill { get; set; }

    public Warrior(string nama, int hp, int attack, string skill) : base(nama, hp, attack)
    {
        Skill = skill;
    }

    public override void TampilkanInfo()
    {
        Console.WriteLine("=== Warrior ===");
        base.TampilkanInfo();
        Console.WriteLine($"Skill  : {Skill}\n");
    }
}

class Mage : Character
{
    public string Skill { get; set; }

    public Mage(string nama, int hp, int attack, string skill) : base(nama, hp, attack)
    {
        Skill = skill;
    }

    public override void TampilkanInfo()
    {
        Console.WriteLine("=== Mage ===");
        base.TampilkanInfo();
        Console.WriteLine($"Skill  : {Skill}\n");
    }
}

class Archer : Character
{
    public string Skill { get; set; }

    public Archer(string nama, int hp, int attack, string skill) : base(nama, hp, attack)
    {
        Skill = skill;
    }

    public override void TampilkanInfo()
    {
        Console.WriteLine("=== Archer ===");
        base.TampilkanInfo();
        Console.WriteLine($"Skill  : {Skill}\n");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== INPUT KARAKTER ===\n");

        // input warrior
        Console.WriteLine("Input data warrior");
        Console.Write("Nama   : ");
        string nama1 = Console.ReadLine();
        Console.Write("Health : ");
        int hp1 = int.Parse(Console.ReadLine());
        Console.Write("Attack : ");
        int attack1 = int.Parse(Console.ReadLine());
        Console.Write("Skill  : ");
        string skill1 = Console.ReadLine();
        Warrior warrior = new Warrior(nama1, hp1, attack1, skill1);
        Console.WriteLine();
        warrior.TampilkanInfo();
        Console.WriteLine();

        // input mage
        Console.WriteLine("Input data mage");
        Console.Write("Nama   : ");
        string nama2 = Console.ReadLine();
        Console.Write("Health : ");
        int hp2 = int.Parse(Console.ReadLine());
        Console.Write("Attack : ");
        int attack2 = int.Parse(Console.ReadLine());
        Console.Write("Skill  : ");
        string skill2 = Console.ReadLine();
        Mage mage = new Mage(nama2, hp2, attack2, skill2);
        Console.WriteLine();
        mage.TampilkanInfo();
        Console.WriteLine();

        // input archer
        Console.WriteLine("Input data archer");
        Console.Write("Nama   : ");
        string nama3 = Console.ReadLine();
        Console.Write("Health : ");
        int hp3 = int.Parse(Console.ReadLine());
        Console.Write("Attack : ");
        int attack3 = int.Parse(Console.ReadLine());
        Console.Write("Skill  : ");
        string skill3 = Console.ReadLine();
        Archer archer = new Archer(nama3, hp3, attack3, skill3);
        Console.WriteLine();
        archer.TampilkanInfo();

        Console.WriteLine("\n===================================\n");

        Console.ReadKey();
    }
}