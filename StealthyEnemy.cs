using Godot;
using System;

public partial class StealthyEnemy : Enemy
{
    public bool inivisible = false;

    public void invisible()
    {
        invisible = true;
        GD.Print("O inimigo está invisível.");
    }

    public void regenerativeEnemy()
    {
        if (invisible)
        {
            _health += 10;
        }
    }
}