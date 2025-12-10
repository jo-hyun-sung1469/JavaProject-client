using UnityEngine;
using TMPro;

public class Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField usernameField;
    [SerializeField] private TMP_InputField passwordField;
    [SerializeField] private GameObject loginUI;
    public TextMeshProUGUI loginLodingText;
    public GameObject mainReturnButton2;//로그인 실패시 사용
    public GameObject LodingTextSetActive;//로딩텍스트 활성화용
    void Start()
    {
        mainReturnButton2.SetActive(false);
    }

    public void OnLoginButtonClicked()
    {
        string username = usernameField.text;
        string password = passwordField.text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            Debug.LogWarning("Username or password is empty");
            return;
        }

        loginUI.SetActive(false);
        LodingTextSetActive.SetActive(true);
        GameServerConnector.Instance.RequestLogin(username, password);

    }


}