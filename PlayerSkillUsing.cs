using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class PlayerSkillUsing : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI Text;
    [SerializeField] private GameObject skillUI;
    [SerializeField] private GameObject SkillButtonUI1;
    [SerializeField] private GameObject SkillButtonUI2;
    [SerializeField] private GameObject TextObject;
    [SerializeField] private TextMeshProUGUI ChangeButtonText;
    [SerializeField] private IsDeadCheck deadCheck;
    [SerializeField] private SkillCooltimeShow skillCooltimeShow;

    public void UseAttack()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(NormalAttack());
    }

    public void UseRecovery()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(HpRecovery());
    }

    public void OnSkillUIOpen()
    {
        skillUI.SetActive(true);
        SkillButtonUI1.SetActive(true);
        SkillButtonUI2.SetActive(false);
        TextObject.SetActive(false);
        ChangeButtonText.text = ">";
    }

    public void OnSkillUIChange()
    {
        if(ChangeButtonText.text == ">")
        {
            SkillButtonUI1.SetActive(false);
            SkillButtonUI2.SetActive(true);
            ChangeButtonText.text = "<";
        }
        else if(ChangeButtonText.text == "<")
        {
            SkillButtonUI1.SetActive(true);
            SkillButtonUI2.SetActive(false);
            ChangeButtonText.text = ">";
        }
    }

    public void OnDoubleAttack()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(Skill(0));
    }

    public void OnIgnoreDefense()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(Skill(1));
    }

    public void OnIncreaseDefense()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(Skill(2));
    }

    public void OnDebuffCreate()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(Skill(3));
    }

    public void OnBuffCreateHpRegeneration()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(Skill(4));
    }

    public void OnBuffCreateIntelligenceRegeneration()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(Skill(5));
    }

    public void OnBarrierCreate()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(Skill(6));
    }

    public void OnHpRecoveryEnhanced()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(Skill(7));
    }

    public void OnAttackPowerUp()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(Skill(8));
    }

    public void OnTradeStrike()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(Skill(9));
    }

    public void OnOverDrive()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(Skill(10));
    }

    public void OnDefensiveReadiness()
    {
        skillUI.SetActive(false);
        TextObject.SetActive(true);
        StartCoroutine(Skill(11));
    }

    IEnumerator NormalAttack()
    {
        long playerId = GameManager.Instance.player.playerId;
        long monsterId = GameManager.Instance.monster.id;

        string url = $"http://localhost:8080/battle/attack?playerId={playerId}&monsterId={monsterId}";

        using (UnityWebRequest req = UnityWebRequest.PostWwwForm(url, ""))
        {
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error: " + req.error);
                yield break;
            }

            // 서버에서 받은 AttackResponse
            AttackResponse res = JsonUtility.FromJson<AttackResponse>(req.downloadHandler.text);

            // ================================
            // 서버 값으로 GameManager의 PlayerEntity/MonsterEntity 갱신
            // ================================
            var player = GameManager.Instance.player;
            var monster = GameManager.Instance.monster;

            // 플레이어
            player.hp = res.playerHp;
            // playerEntity에는 공격력, 체력 등 필요한 값만 업데이트
            if (res.player != null)
            {
                player.attackDamage = res.player.attackDamage;
                player.hp = res.player.hp; // 필요하면 maxHp도 갱신 가능
                player.level = res.player.level;
                player.defence = res.player.defence;
                player.intelligence = res.player.intelligence;
            }
            Debug.Log(res.isMonsterDead + " " + res.isPlayerDead);

            // 몬스터
            monster.hp = res.monsterHp;
            if (res.monster != null)
            {
                monster.attackDamage = res.monster.attackDamage;
                monster.Defence = res.monster.defence;
                monster.agility = res.monster.agility;
                monster.level = res.monster.level;
            }
            //Debug.Log(res.isMonsterDead + " " + res.isPlayerDead);//false false?
            ////문제
            // ================================
            // UI 갱신
            // ================================
            PlayerStatus.Instance.PlayerStatusMake();

            // ================================
            // 공격 로그 출력
            // ================================
            if (res.attackAvoidToMonster)
                Text.text = "몬스터가 플레이어의 공격을 회피했습니다!\n";
            else
                Text.text = $"플레이어가 몬스터에게 {res.damageToMonster}의 데미지를 입혔습니다!\n";
            if (res.attackAvoidToPlayer)
                Text.text += "플레이어가 몬스터의 공격을 회피했습니다!\n";
            else
                Text.text += $"몬스터가 플레이어에게 {res.damageToPlayer}의 데미지를 입혔습니다!\n";
            Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
            skillCooltimeShow.SkillCooltimeUpdate();
            deadCheck.IsDeadChecking(res.isPlayerDead, res.isMonsterDead);
        }
    }

    IEnumerator HpRecovery()
    {
        long playerId = GameManager.Instance.player.playerId;
        long monsterId = GameManager.Instance.monster.id;

        string url = $"http://localhost:8080/battle/recovery?playerId={playerId}&monsterId={monsterId}";

        using (UnityWebRequest req = UnityWebRequest.PostWwwForm(url, ""))
        {
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error: " + req.error);
                yield break;
            }

            // 서버에서 받은 AttackResponse
            AttackResponse res = JsonUtility.FromJson<AttackResponse>(req.downloadHandler.text);

            // ================================
            // 서버 값으로 GameManager의 PlayerEntity/MonsterEntity 갱신
            // ================================
            var player = GameManager.Instance.player;
            var monster = GameManager.Instance.monster;

            // 플레이어
            player.hp = res.playerHp;
            // playerEntity에는 공격력, 체력 등 필요한 값만 업데이트
            if (res.player != null)
            {
                player.attackDamage = res.player.attackDamage;
                player.hp = res.player.hp; // 필요하면 maxHp도 갱신 가능
                player.level = res.player.level;
                player.defence = res.player.defence;
                player.intelligence = res.player.intelligence;
            }

            // 몬스터
            monster.hp = res.monsterHp;
            if (res.monster != null)
            {
                monster.attackDamage = res.monster.attackDamage;
                monster.Defence = res.monster.defence;
                monster.agility = res.monster.agility;
                monster.level = res.monster.level;
            }

            // ================================
            // UI 갱신
            // ================================
            PlayerStatus.Instance.PlayerStatusMake();

            // ================================
            // 공격 로그 출력
            // ================================
            Debug.Log(res.healToPlayer);
            Text.text = $"플레이어가 hpRecovery 스킬을 사용하여 player의 체력을 {res.healToPlayer}만큼 회복하였습니다\n";
            if (res.attackAvoidToPlayer)
                Text.text += "플레이어가 몬스터의 공격을 회피했습니다\n";
            else
                Text.text += $"몬스터가 플레이어에게 {res.damageToPlayer}의 데미지를 입혔습니다!\n";
            Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
            skillCooltimeShow.SkillCooltimeUpdate();
            deadCheck.IsDeadChecking(res.isPlayerDead, res.isMonsterDead);

        }
    }

    IEnumerator Skill(int skillIndex)
    {
        long playerId = GameManager.Instance.player.playerId;
        long monsterId = GameManager.Instance.monster.id;

        string url = $"http://localhost:8080/battle/skill?playerId={playerId}&skillId={skillIndex}&monsterId={monsterId}";

        using (UnityWebRequest req = UnityWebRequest.PostWwwForm(url, ""))
        {
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error: " + req.error);
                yield break;
            }

            // 서버에서 받은 AttackResponse
            AttackResponse res = JsonUtility.FromJson<AttackResponse>(req.downloadHandler.text);

            // ================================
            // 서버 값으로 GameManager의 PlayerEntity/MonsterEntity 갱신
            // ================================
            var player = GameManager.Instance.player;
            var monster = GameManager.Instance.monster;

            // 플레이어
            //player.hp = res.playerHp;
            // playerEntity에는 공격력, 체력 등 필요한 값만 업데이트
            if (res.player != null)
            {
                player.attackDamage = res.player.attackDamage;
                player.hp = res.player.hp; // 필요하면 maxHp도 갱신 가능
                player.level = res.player.level;
                player.defence = res.player.defence;
                player.intelligence = res.player.intelligence;
            }

            // 몬스터
            monster.hp = res.monsterHp;
            if (res.monster != null)
            {
                monster.attackDamage = res.monster.attackDamage;
                monster.hp = res.monster.hp;
                monster.Defence = res.monster.defence;
                monster.agility = res.monster.agility;
                monster.level = res.monster.level;
            }
            Debug.Log(res.isMonsterDead + " dd " + res.isPlayerDead);
            Debug.Log(res.monster + " " + res.player);

            // ================================
            // UI 갱신
            // ================================
            PlayerStatus.Instance.PlayerStatusMake();

            switch (skillIndex)
            {
                case 0:
                    if (res.attackAvoidToMonster)
                        Text.text = "몬스터가 플레이어의 공격을 회피했습니다!\n";
                    else
                        Text.text = $"플레이어가 doubleDamage스킬로 몬스터에게 {res.damageToMonster}의 데미지를 입혔습니다!\n";
                    if(res.attackAvoidToPlayer)
                        Text.text += "플레이어가 몬스터의 공격을 회피했습니다!\n";
                    else
                        Text.text += $"몬스터가 플레이어에게 {res.damageToPlayer}의 데미지를 입혔습니다!\n";
                    Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
                    break;
                case 1:
                    if (res.attackAvoidToMonster)
                        Text.text = "몬스터가 플레이어의 공격을 회피했습니다!\n";
                    else
                        Text.text = $"플레이어가 IgnoreDefense스킬로 몬스터에게 {res.damageToMonster}의 데미지를 입혔습니다!\n";
                    if (res.attackAvoidToPlayer)
                        Text.text += "플레이어가 몬스터의 공격을 회피했습니다!\n";
                    else
                        Text.text += $"몬스터가 플레이어에게 {res.damageToPlayer}의 데미지를 입혔습니다!\n";
                    Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
                    break;
                case 2:
                    if (res.attackAvoidToPlayer)
                        Text.text = "플레이어가 몬스터의 공격을 회피했습니다!\n";
                    else
                        Text.text = $"플레이어가 increaseDefense스킬을 사용하여 {res.damageToPlayer}만큼의 데미지를 얻었습니다.\n";
                    Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
                    break;
                case 3:
                    Text.text = $"플레이어가 debuffCreate스킬로 몬스터에게 체력 감소 디버프를 주었습니다\n";
                    if(res.attackAvoidToPlayer)
                        Text.text += "플레이어가 몬스터의 공격을 회피했습니다!\n";
                    else
                        Text.text += $"몬스터가 플레이어에게 {res.damageToPlayer}의 데미지를 입혔습니다!\n";
                    Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
                    break;
                case 4:
                    Text.text = $"플레이어가 buffCreateHpRegeneration스킬로 체력 회복 버프를 생성시켰습니다.\n";
                    if (res.attackAvoidToPlayer)
                        Text.text += "플레이어가 몬스터의 공격을 회피했습니다!\n";
                    else
                        Text.text += $"몬스터가 플레이어에게 {res.damageToPlayer}의 데미지를 입혔습니다!\n";
                    Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
                    break;
                case 5:
                    Text.text = $"플레이어가 buffCreateIntelligenceRegeneration스킬로 마나 회복 버프를 생성시켰습니다.\n";
                    if(res.attackAvoidToPlayer)
                        Text.text += "플레이어가 몬스터의 공격을 회피했습니다!\n";
                    else
                        Text.text += $"몬스터가 플레이어에게 {res.damageToPlayer}의 데미지를 입혔습니다!\n";
                    Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
                    break;
                case 6:
                    Text.text = $"플레이어가 barrierCreate스킬을 사용하여 배리어를 {res.barrierToPlayer}만큼 생성 또는 증가시켰습니다\n";
                    if(res.attackAvoidToPlayer)
                        Text.text += "플레이어가 몬스터의 공격을 회피했습니다!\n";
                    else
                        Text.text += $"몬스터가 플레이어에게 {res.damageToPlayer}의 데미지를 입혔습니다!\n";
                    Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
                    break;
                case 7:
                    Text.text = $"플레이어가 hpRecovery Enhanced스킬을 사용하여 player의 체력을 {res.healToPlayer}만큼 회복하였습니다\n";
                    if (res.attackAvoidToPlayer)
                        Text.text += "플레이어가 몬스터의 공격을 회피했습니다\n";
                    else
                        Text.text += $"몬스터가 플레이어에게 {res.damageToPlayer}의 데미지를 입혔습니다!\n";
                        Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
                    break;

                case 8:
                    Text.text = $"플레이어가 attackPowerUp스킬을 사용하여 1.25배 만큼 공격력이 상승했습니다\n";
                    if (res.attackAvoidToMonster)
                        Text.text += "몬스터가 플레이어의 공격을 회피했습니다!\n";
                    else
                        Text.text += $"플레이어가 몬스터에게 {res.damageToMonster}의 데미지를 입혔습니다!\n";
                    if (res.attackAvoidToPlayer)
                        Text.text += "플레이어가 몬스터의 공격을 회피했습니다!\n";
                    else
                        Text.text += $"몬스터가 플레이어에게 {res.damageToPlayer}의 데미지를 입혔습니다!\n";
                    Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
                    break;
                case 9:
                    if (res.attackAvoidToMonster)
                        Text.text = "몬스터가 플레이어의 공격을 회피했습니다!\n";
                    else
                        Text.text = $"플레이어가 tradeStrike스킬로 체력 50을 소모 후 몬스터에게 {res.damageToMonster}의 데미지를 입혔습니다!\n";
                    if (res.attackAvoidToPlayer)
                        Text.text += "플레이어가 몬스터의 공격을 회피했습니다!\n";
                    else
                        Text.text += $"몬스터가 플레이어에게 {res.damageToPlayer}의 데미지를 입혔습니다!\n";
                    Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
                    break;
                case 10:
                    if (res.attackAvoidToMonster)
                        Text.text = "몬스터가 플레이어의 공격을 회피했습니다!\n";
                    else
                        Text.text = $"플레이어가 OverDrive스킬로 몬스터에게 {res.damageToMonster}의 데미지를 입혔습니다!\n";
                    if(res.attackAvoidToPlayer)
                        Text.text += "플레이어가 몬스터의 공격을 회피했습니다!\n";
                    else
                        Text.text += $"몬스터가 플레이어에게 {res.damageToPlayer}의 데미지를 입혔습니다!\n";
                    Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
                    break;
                case 11:
                    Text.text = $"플레이어가 defensiveReadiness스킬로 베리어를 {res.barrierToPlayer}만큼 생성 또는 증가시켰습니다!\n";
                    if (res.attackAvoidToPlayer)
                        Text.text += "플레이어가 몬스터의 공격을 회피했습니다!\n";
                    else
                        Text.text += $"몬스터가 플레이어에게 {res.damageToPlayer}의 데미지를 입혔습니다!\n";
                    Text.text += $"남은 체력: {res.playerHp}    남은 몬스터 체력: {res.monsterHp}";
                    break;

            }
            Debug.Log(res.monsterHp);
            skillCooltimeShow.SkillCooltimeUpdate();
            deadCheck.IsDeadChecking(res.isPlayerDead, res.isMonsterDead);
        }
    }
}
