using Godot;
using System;

public partial class Enemy : Node
{
    private int _health = 100;
    public int Velocity = 100;

    public void ReceiveDamage(int damage)
    {
        _health -= damage;
        GD.Print($"Um ataque de {damage} atingiu o inimigo.");
    }

    public int DisplayStatus()
    {
        GD.Print($"O inimigo tem {_health} de vida.");
        return _health;
    }

    public void Move()
    {
        GD.Print("O inimigo está se movendo.");
    }

    public void IsDead()
    {
        if (_health <= 0)
        {
            GD.Print("O inimigo está morto");
        }
        else
        {
            GD.Print("O inimigo está vivo");
        }
    }
}