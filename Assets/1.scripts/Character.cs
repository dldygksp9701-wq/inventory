using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Character
{
    public string name;
    public int hp;
    public int damage;
    public int defanse;
    public int critical;
    public int lv;
    public float exp;
    public float totalExp;
    public string description;

    public Character(int hp, int damage, int defanse, int critical,string name , int lv, float exp, float totalExp)
    {
        this.hp = hp;
        this.damage = damage;
        this.defanse = defanse;
        this.critical = critical;
        this.name = name;
        this.lv = lv;
        this.exp = exp;
        this.totalExp = totalExp;
    }

  
}
