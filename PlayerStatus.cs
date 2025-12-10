using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class PlayerStatus : MonoBehaviour
{
    public static PlayerStatus Instance { get; private set; }

    // 서버에서 받은 플레이어 상태 데이터 저장
    public PlayerStateResponse state;
    public MonsterDTO monsterState;

    private void Awake()
    {
        // 싱글톤 설정
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayerStatusMake()
    {
        // 게임 시작 시 상태 요청
        StartCoroutine(GetPlayerState());
        StartCoroutine(GetMonsterState());
    }
    IEnumerator GetPlayerState()
    {
        string url = "http://localhost:8080/player/state?playerId=" + GameManager.Instance.player.playerId;

        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error: " + req.error);
                yield break;
            }

            // 서버 JSON 응답
            string jsonString = req.downloadHandler.text;

            // JSON → C# 데이터로 변환
            state = JsonUtility.FromJson<PlayerStateResponse>(jsonString);
        }
    }

    IEnumerator GetMonsterState()
    {
        string url = "http://localhost:8080/monster/state?monsterId=" + GameManager.Instance.monster.id;

        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error: " + req.error);
                yield break;
            }

            // 서버 JSON 응답
            string jsonString = req.downloadHandler.text;

            // JSON → C# 데이터로 변환
            monsterState = JsonUtility.FromJson<MonsterDTO>(jsonString);
        }
    }
}
