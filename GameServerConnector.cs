using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public class GameServerConnector : MonoBehaviour
{
    [SerializeField] private Login login;
    [SerializeField] private changeScene changeSceneObject;
    private const string ServerUrl = "http://localhost:8080/player"; // 서버 주소에 맞게 변경하세요!
    private const string MonsterUrl = "http://localhost:8080/monster";

    public static GameServerConnector Instance { get; private set; }

    private void Awake()
    {
        // 싱글톤 패턴 구현
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 씬 전환 시 유지
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // =============================================================
    // 로그인 요청
    // =============================================================
    public void RequestLogin(string username, string password)
    {
        LoginRequest req = new LoginRequest
        {
            username = username,
            password = password
        };

        // JSON 직렬화 (Serialization)
        string jsonRequest = JsonUtility.ToJson(req);
        login.loginLodingText.text = "로그인 중...";
        login.loginLodingText.color = Color.gray;
        // 코루틴 시작
        StartCoroutine(SendLogin(jsonRequest));
    }

    private IEnumerator SendLogin(string jsonRequest)
    {
        string loginEndpoint = ServerUrl + "/login";

        // 1. UnityWebRequest 생성
        UnityWebRequest request = new UnityWebRequest(loginEndpoint, "POST");

        // 2. 요청 본문(Payload) 설정
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonRequest);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        // 3. 헤더 설정 (JSON 타입 명시)
        request.SetRequestHeader("Content-Type", "application/json");

        // 4. 요청 전송 및 응답 대기
        yield return request.SendWebRequest();

        // 5. 응답 결과 처리
        if (request.result != UnityWebRequest.Result.Success)
        {
            login.loginLodingText.text = "로그인 실패!";
            login.loginLodingText.color = Color.red;
            login.mainReturnButton2.SetActive(true);
            Debug.LogError($"Login Failed: {request.error}");
        }
        else
        {
            // JSON 역직렬화 (Deserialization)
            string jsonResponse = request.downloadHandler.text;
            AuthResponse res = JsonUtility.FromJson<AuthResponse>(jsonResponse);
            GameManager.Instance.HandleLoginSuccess(res);
            login.loginLodingText.text = "로그인 성공!";
            login.loginLodingText.color = Color.green;
            changeSceneObject.change();
            Debug.Log($"Login Success! Player ID: {res.playerId}, Level: {res.level}");
            // TODO: 플레이어 데이터(res)를 게임 내에 저장하는 로직
        }
    }


    // =============================================================
    // 2. 몬스터 생성 요청
    // =============================================================
    public void RequestMonsterCreate(long playerId)
    {
        StartCoroutine(SendMonsterCreate(playerId));
    }

    private IEnumerator SendMonsterCreate(long playerId)
    {
        string url = MonsterUrl + "/create?playerId=" + playerId;


        UnityWebRequest request = new UnityWebRequest(url, "POST");
        request.downloadHandler = new DownloadHandlerBuffer();

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Monster Create Failed: " + request.error);
        }
        else
        {
            string json = request.downloadHandler.text;
            AuthResponse_Monster res = JsonUtility.FromJson<AuthResponse_Monster>(json);

            // GameManager에 몬스터 저장
            GameManager.Instance.saveMonsterInfo(res);

            Debug.Log("Monster Created! Monster ID: " + res.id);
        }
    }

    // =============================================================
    // 전투 후 저장 요청
    // =============================================================
    //public void RequestSave(AuthResponse dataToSave)
    //{
    //    string jsonRequest = JsonUtility.ToJson(dataToSave);
    //    StartCoroutine(SendSave(jsonRequest));
    //}

    //private IEnumerator SendSave(string jsonRequest)
    //{
    //    string saveEndpoint = ServerUrl + "/save";

    //    UnityWebRequest request = new UnityWebRequest(saveEndpoint, "POST");

    //    byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonRequest);
    //    request.uploadHandler = new UploadHandlerRaw(bodyRaw);
    //    request.downloadHandler = new DownloadHandlerBuffer();
    //    request.SetRequestHeader("Content-Type", "application/json");

    //    yield return request.SendWebRequest();

    //    if (request.result != UnityWebRequest.Result.Success)
    //    {
    //        Debug.LogError($"Save Failed: {request.error}");
    //    }
    //    else
    //    {
    //        // 서버에서 "OK" 문자열이 반환됨
    //        Debug.Log($"Save Success: {request.downloadHandler.text}");
    //    }
    //}
}