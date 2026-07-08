var game1 = new Game(new MedievalFactory());
Console.WriteLine(game1.StartBattle());

var game2 = new Game(new SciFiFactory());
Console.WriteLine(game2.StartBattle());

public interface IEnemy
{
    string Describe();
}

public interface IWeapon
{
    string Attack();
}

public class Orc : IEnemy
{
    public string Describe()
    {
        return "Medieval Crazy Creature";
    }
}

public class Alien : IEnemy
{
    public string Describe()
    {
        return "Modern Unidentified Creature";
    }

}

public class Sword : IWeapon
{
    public string Attack()
    {
        return "Smashing with fury";
    }
}

public class LaserGun : IWeapon
{
    public string Attack()
    {
        return "Bleeping into oblivion";
    }
}

public abstract class ThemeFactoryBase
{
    public abstract IWeapon CreateWeapon();
    public abstract IEnemy CreateEnemy();
}

public class MedievalFactory : ThemeFactoryBase
{
    public override IWeapon CreateWeapon()
    {
        return new Sword();
    }

    public override IEnemy CreateEnemy()
    {
        return new Orc();
    }

}

public class SciFiFactory  : ThemeFactoryBase
{
    public override IWeapon CreateWeapon()
    {
        return new LaserGun();
    }

    public override IEnemy CreateEnemy()
    {
        return new Alien();
    }

}

public class Game
{
    private IEnemy Enemy;
    private IWeapon Weapon;

    public Game(ThemeFactoryBase themeFactory)
    {
        Enemy = themeFactory.CreateEnemy();
        Weapon = themeFactory.CreateWeapon();
    }

    public string StartBattle()
    {
        return 
            $"""
                {Enemy.Describe()} -- {Weapon.Attack()}
            """;
        
    }
}