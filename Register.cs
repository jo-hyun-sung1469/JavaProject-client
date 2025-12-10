using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Register : MonoBehaviour
{
    [SerializeField] private string nickname;
    [SerializeField] private string password;
    public TMP_InputField InputFieldID;
    public TMP_InputField InputFieldPassword;
    private bool notDuplication = false;
    private bool nicknameChanged = false;
    [SerializeField] private TextMeshProUGUI duplicationCheck;
    [SerializeField] private Toggle toggle;

    void Start()
    {
        toggle.isOn = false;
    }

    public void OngetNickname()
    {
        nickname = InputFieldID.text;
        notDuplication = false;
        toggle.isOn = false;
        if (nicknameChanged)
            duplicationCheck.text = "다시 검사해 주세요";
    }
    public void OngetPassword()
    {
        password = InputFieldPassword.text;
    }
    public void OnCheckID()
    {
        StartCoroutine(CheckUsername(nickname));//코루틴 시작할떈
        //StartCoroutine(코루틴 이름(매개변수)) 형식으로 해야한다

    }

    public void OnStartRegister()
    {
        if(notDuplication)
            StartCoroutine(RegisterRequest(nickname, password));
        else
            duplicationCheck.text = "닉네임 중복체크를 해주세요!";
    }

    IEnumerator CheckUsername(string username)
    {
        string url = "http://localhost:8080/auth/checkUsername?username=" + username;

        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                req.downloadHandler.text.Trim();
                if (req.downloadHandler.text == "EXISTS")
                    duplicationCheck.text = "이미 존재하는 닉네임";
                else
                {
                    duplicationCheck.text = "사용 가능한 닉네임!";
                    notDuplication = true;
                    toggle.isOn = true;
                    nicknameChanged = true;
                }
            }
            else
            {
                Debug.Log("서버 오류: " + req.error);
            }
        }
    }


    IEnumerator RegisterRequest(string username, string password)
    {
        var form = new WWWForm();
        form.AddField("username", username);
        form.AddField("password", password);

        using (UnityWebRequest req = UnityWebRequest.Post("http://localhost:8080/auth/register", form))
        {
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
                duplicationCheck.text = "회원가입 성공!";
            else
            {
                duplicationCheck.text = "회원가입 실패!";
                Debug.Log("서버 오류: " + req.error);
            }
        }
    }
}
