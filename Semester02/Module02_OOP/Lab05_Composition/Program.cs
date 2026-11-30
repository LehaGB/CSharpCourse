


Sound sounds = new Sound("Чик-Чик");

Pistol pistol = new Pistol(sounds);

Humanoid hero = new Humanoid("ДолбоЁж", pistol);

hero.PrintInfo();

if (hero.CurrentWeapon is IReloadable reloadable)
{
    reloadable.Reloading();
}

Console.WriteLine();

Sword sword = new Sword();
hero.ChangeWeapon(sword);

if(hero.CurrentWeapon is IReloadable r)
{
    r.Reloading();
}
else
{
    Console.WriteLine($"{hero.CurrentWeapon.WeaponName} не умеет перезаряжаться");
}


abstract class Character
{
    public string Name { get; }
    public abstract string CharacterType { get; }
    protected Character(string name)
    {
        Name = name;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"{Name} : {CharacterType}");
    }
}

abstract class Weapon
{
    public abstract string WeaponName { get; }
}

interface IReloadable
{
    void Reloading();
}

class Sound
{
    public string FileName { get; }
    public Sound(string fileName)
    {
        FileName = fileName;
    }

    public void Play()
    {
        Console.WriteLine($"Играет {FileName}");
    }
}

class Humanoid : Character
{
    public override string CharacterType => "Гуманоид";

    private Weapon _weapon;

    public Humanoid(string name,  Weapon weapon) : base(name)
    {
        _weapon = weapon;
    }


    public Weapon CurrentWeapon => _weapon;

    public void ChangeWeapon(Weapon newWeapon)
    {
        _weapon = newWeapon;
        Console.WriteLine($"{Name} взял {newWeapon.WeaponName}");
    }
}

class SpiderMan : Character
{
    public override string CharacterType => "Человек паук";

    private Weapon _weapon;

    public SpiderMan(string name, Weapon weapon) : base(name)
    {
        _weapon = weapon;
    }
}
class Pistol : Weapon, IReloadable
{
    public override string WeaponName => "Пистолет";

    private Sound _sound;

    public Pistol(Sound sound)
    {
        _sound = sound;
    }
    public void Reloading()
    {
        Console.WriteLine($"Оружие : {WeaponName} перезаряжается");
        _sound.Play();
    }
}
class Sword : Weapon
{
    public override string WeaponName => "Меч";
}

