using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class Test : MonoBehaviour//서버 연동이 잘되는지 확인하는 스크립트
{
    void Start()
    {
        StartCoroutine(TestLogin());
    }

    IEnumerator TestLogin()
    {
        string url = "http://localhost:8080/player/login";  // 서버 주소
        string json = "{\"username\":\"testuser\", \"password\":\"password123\"}";

        UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");

        Debug.Log("서버에 요청 보내는 중...");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("서버 응답 성공: " + request.downloadHandler.text);
        }
        else
        {
            Debug.LogError("서버 요청 실패: " + request.error);
        }
    }
}
