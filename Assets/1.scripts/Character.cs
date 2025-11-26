using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Character
{
    public int hp;
    public int damage;
    public int defanse;
    public int critical;

    public Character(int hp, int damage, int defanse, int critical)
    {
        this.hp = hp;
        this.damage = damage;
        this.defanse = defanse;
        this.critical = critical;
    }
}
