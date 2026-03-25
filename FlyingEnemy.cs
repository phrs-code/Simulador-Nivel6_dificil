using Godot;
using System;

public partial class FlyingEnemy : Enemy
{
    public decimal Altitude = 15;

    public virtual void Move()
    {
        GD.Print("O inimigo se move a partir de voo");
    }
    public void fly()
    {
        GD.Print($"O inimigo está voando a uma altitude de {Altitude}m");
    }
}