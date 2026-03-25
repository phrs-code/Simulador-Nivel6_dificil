using Godot;
using System;

public partial class EnemyWithAttack : Enemy
{
    private int Attack = 10;

    public void attackPlayer (int damage)
    {
        GD.Print($"O inimigo realizou um ataque de {damage} de dano a você.");
    }
} 