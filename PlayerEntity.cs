using System;
public class PlayerEntity
{
    public long playerId;
    public string username;
    public int level;
    public int statistics;
    public int hp;
    public int maxHp;
    public int attackDamage;
    public int basicattack;
    public int defence;
    public int agility;
    public int intelligence;
    public int maxIntelligence;
    public int[] skillCooldown;
    public int[] buffCount;
    public int barrier;

    public void UpdateFromDTO(PlayerStateResponse dto)
    {
        this.hp = dto.hp;
        this.maxHp = dto.maxHp;
        

        this.level = dto.level;
        this.attackDamage = dto.attackDamage;
        this.basicattack = dto.basicattack;
        this.defence = dto.defence;
        this.agility = dto.agility;

        this.intelligence = dto.intelligence;
        this.maxIntelligence = dto.maxIntelligence;

        this.skillCooldown = dto.skillCooldown;
    }
}