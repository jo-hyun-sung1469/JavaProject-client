using TMPro;
using UnityEngine;

public class StatusWindow : MonoBehaviour
{
    [SerializeField] private LayerMask layerMaskPlayer = 1 << 3;
    [SerializeField] private LayerMask layerMaskMonster = 1 << 6;
    [SerializeField] private GameObject PlayerUI;
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField] private GameObject textObject;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, Vector2.zero, 50, layerMaskPlayer, -10, 10);
            if (hit.collider != null)
            {
                textObject.SetActive(true);
                OpenStatusWindow();
            }

            RaycastHit2D hit2 = Physics2D.Raycast(ray.origin, Vector2.zero, 50, layerMaskMonster, -10, 10);
            if (hit2.collider != null)
            {
                textObject.SetActive(true);
                OpenMonsterStatusWindow();
            }
        }
    }

    public void OpenStatusWindow()
    {
        PlayerUI.SetActive(false);
        var player = PlayerStatus.Instance.state;

        // 여기서 player의 상태 정보를 UI에 반영하는 코드를 작성하세요.
        statusText.text = player.name +
                           " / Level: " + player.level + "\n" +
                           "HP: " + player.hp + "/" + player.maxHp + "  베리어" + player.barrier + "  HP회복 버프 : " + player.buffCount[0] + "턴 남음\n" +
                           "Attack Damage: " + player.attackDamage +
                           "    Defence: " + player.defence + "    Agility: " + player.agility + "\n" +
                           "Intelligence: " + player.intelligence + "/" + player.maxIntelligence  + "  마나 회복 버프" + player.buffCount[1] + "턴 남음\n" +
                           "Skill Cooldown: " + string.Join(", ", player.skillCooldown) + "\n";
    }

    public void OpenMonsterStatusWindow()
    {
        PlayerUI.SetActive(false);
        var monster = PlayerStatus.Instance.monsterState;

        statusText.text = monster.name +
                           " / Level: " + monster.level + "\n" +
                           "HP: " + monster.hp + "/" + monster.maxHp + "  디버프:" + monster.debuffcount + "턴 남음\n" +
                           "Attack Damage: " + monster.attackDamage +
                           "    Defence: " + monster.defence + "    Agility: " + monster.agility + "\n";
    }
}