using UnityEngine;

public class ButtonClickScript : MonoBehaviour
{
    [SerializeField] private GameObject membershipAndLoginPanel;
    [SerializeField] private GameObject membershipUI;
    [SerializeField] private GameObject gameTitle;
    [SerializeField] private GameObject joinMembershipAndLoginButton;
    [SerializeField] private GameObject loginUI;
    [SerializeField] private GameObject loginError_returnToMain;
    [SerializeField] private GameObject loginLodingText;
    public void OnJoinTheMembership()
    {
        membershipAndLoginPanel.SetActive(true);
        membershipUI.SetActive(true);
        gameTitle.SetActive(false);
        joinMembershipAndLoginButton.SetActive(false);
        loginUI.SetActive(false);
        loginError_returnToMain.SetActive(false);
    }

    public void OnReturnToMain()
    {
        membershipAndLoginPanel.SetActive(false);
        membershipUI.SetActive(false);
        gameTitle.SetActive(true);
        joinMembershipAndLoginButton.SetActive(true);
        loginUI.SetActive(false);
        loginError_returnToMain.SetActive(false);
    }

    public void OnLogIn()
    {
        membershipAndLoginPanel.SetActive(true);
        membershipUI.SetActive(false);
        gameTitle.SetActive(false);
        joinMembershipAndLoginButton.SetActive(false);
        loginUI.SetActive(true);
        loginError_returnToMain.SetActive(false);
    }

    public void error_returnToMain()
    {
        membershipAndLoginPanel.SetActive(false);
        membershipUI.SetActive(false);
        gameTitle.SetActive(true);
        joinMembershipAndLoginButton.SetActive(true);
        loginUI.SetActive(false);
        loginError_returnToMain.SetActive(false);
        loginLodingText.SetActive(false);
    }
}
