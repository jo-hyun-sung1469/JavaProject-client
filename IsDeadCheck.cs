using TMPro;
using UnityEngine;

public class IsDeadCheck : MonoBehaviour
{
    private bool playerDeadHandled = false;
    private bool monsterDeadHandled = false;
    [SerializeField] private changeScene changeScene;
    [SerializeField] private TextMeshProUGUI victoryText;

    public void IsDeadChecking(bool playerdead, bool monsterdead)
    {
        CheckPlayerDead(playerdead);
        CheckMonsterDead(monsterdead);
    }

    private void CheckPlayerDead(bool playerdead)
    {
        if (GameManager.Instance.player == null) return;

        // 이미 처리했으면 더 이상 실행 안함
        if (playerDeadHandled) return;

        if (playerdead)
        {
            playerDeadHandled = true;
            OnPlayerDead();
        }
    }

    private void CheckMonsterDead(bool monsterdead)
    {
        Debug.Log("실핻됨");
        if (GameManager.Instance.monster == null) {
            Debug.Log("몬스터가 Null값을 가지고 있습니다");
            return;
        }

        if (monsterDeadHandled) return;

        if (monsterdead)
        {
            Debug.Log("몬스터의 체력이 0입니다");
            monsterDeadHandled = true;
            OnMonsterDead();
        }
    }

    // =====================================
    // 플레이어 죽음 처리
    // =====================================
    private void OnPlayerDead()
    {
        Debug.Log("플레이어 사망 처리 실행");
        changeScene.Dead();
        monsterDeadHandled = false;
    }

    // =====================================
    // 몬스터 죽음 처리
    // =====================================
    private void OnMonsterDead()
    {
        victoryText.text = "몬스터를 처리했습니다!\n다음 스테이지로 넘어갑니다";
        Debug.Log("몬스터 처치 완료, 다음 스테이지로 이동");
        changeScene.nextStage();
        victoryText.text = "";
        monsterDeadHandled = false;
    }
}
