using System;

[Serializable]
public class PlayerStateResponse
{
    public string name;
    public int hp;
    public int maxHp;
    public int intelligence;
    public int maxIntelligence;
    public int level;
    public int attackDamage;
    public int defence;
    public int agility;
    public int basicattack;
    public int barrier;
    public int[] skillCooldown;
    public int[] buffCount;
}
