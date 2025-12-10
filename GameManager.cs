using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public PlayerEntity player;
    public MonsterEntity monster;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        DontDestroyOnLoad(gameObject); // 씬 전환해도 유지
    }
    public void HandleLoginSuccess(AuthResponse response)
    {
        // 1. AuthResponse → Player 변환
        PlayerEntity loggedInPlayer = new PlayerEntity
        {
            playerId = response.playerId,
            username = response.username,
            level = response.level,
            statistics = response.statistics,
            hp = response.hp,
            maxHp = response.maxHp,
            attackDamage = response.attackDamage,
            basicattack = response.basicattack,
            defence = response.defence,
            agility = response.agility,
            intelligence = response.intelligence,
            maxIntelligence = response.maxIntelligence,
            barrier = response.barrier,
            skillCooldown = response.skillCooldown,
            buffCount = response.buffCount
        };

        // 2. GameManager에 저장
        GameManager.Instance.player = loggedInPlayer;
        Debug.Log("Player data saved in GameManager!");
        GameServerConnector.Instance.RequestMonsterCreate(response.playerId);
    }

    public void saveMonsterInfo(AuthResponse_Monster response_Monster)
    {
        MonsterEntity monsterInfo = new MonsterEntity
        {
            id = response_Monster.id,
            playerId = response_Monster.playerId,
            name = response_Monster.name,
            hp = response_Monster.hp,
            maxHp = response_Monster.maxHp,
            Defence = response_Monster.Defence,
            agility = response_Monster.agility,
            attackDamage = response_Monster.attackDamage,
            level = response_Monster.level,
            debuffcount = response_Monster.debuffcount
        };

        GameManager.Instance.monster = monsterInfo;
        Debug.Log("Monster data saved in GameManager!");
        PlayerStatus.Instance.PlayerStatusMake();
    }
}