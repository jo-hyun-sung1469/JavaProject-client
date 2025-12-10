using System;
[Serializable]
public class AttackResponse
{
    public int damageToMonster;
    public int healToPlayer;
    public bool attackAvoidToPlayer;
    public bool attackAvoidToMonster;
    public int barrierToPlayer;
    public int monsterHp;

    public bool isMonsterDead;
    public bool isPlayerDead;

    public int damageToPlayer;
    public int playerHp;

    public PlayerStateResponse player;
    public MonsterDTO monster;
}
