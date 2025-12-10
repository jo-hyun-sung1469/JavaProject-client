using TMPro;
using UnityEngine;

public class SkillCooltimeShow : MonoBehaviour
{
    [SerializeField]private TextMeshProUGUI[] SkillCooltimetext = new TextMeshProUGUI[12];
    string[] SkillName = new string[12];

    private void Awake()
    {
        for(int i = 0; i < SkillCooltimetext.Length; i++)
        {
            SkillName[i] = SkillCooltimetext[i].text;
        }
    }


    public void SkillCooltimeUpdate()
    {
        for (int i = 0; i < GameManager.Instance.player.skillCooldown.Length; i++)
        {
            if(PlayerStatus.Instance.state.skillCooldown[i] == 0)
            {
                SkillCooltimetext[i].text = SkillName[i];
                continue;
            }
            else
                SkillCooltimetext[i].text = PlayerStatus.Instance.state.skillCooldown[i].ToString() + "턴 남음";
        }
    }
}
