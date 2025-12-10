using NUnit.Framework.Constraints;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class changeScene : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI successText;
    [SerializeField] private Image blackScreen;
    [SerializeField] private SpriteRenderer[] enemyPrefabs = new SpriteRenderer[4];
    [SerializeField] private SpriteRenderer[] enemy1 = new SpriteRenderer[3];
    [SerializeField] private bool enemy1Active = false;
    [SerializeField] private GameObject PlayerUI;
    private float PlayerUITransformY;
    public float fadeTime = 3.0f;
    [SerializeField] private GameObject statusWindow;
    private RectTransform blackScreenRectTransform;
    [SerializeField] private Image MainImage;
    [SerializeField] private TextMeshProUGUI DeadText;
    [SerializeField] private GameObject DeadTextObject;

    private void Awake()
    {
        PlayerUITransformY = PlayerUI.transform.position.y;
        statusWindow.SetActive(false);
        blackScreenRectTransform = blackScreen.GetComponent<RectTransform>();
    }

    public void change()
    {
        StartCoroutine(FadeSequence());
    }

    public void nextStage()
    {
        StartCoroutine(FadeSequenceNextStage());
    }

    public void Dead()
    {
        StartCoroutine(FadeSequenceDead());
    }

    IEnumerator FadeSequence()
    {
        // 1. 텍스트 페이드 아웃
        yield return StartCoroutine(FadeText(successText));

        successText.gameObject.SetActive(false);

        // 2. 검은 화면 페이드 아웃
        yield return StartCoroutine(FadeImage(blackScreen));

        blackScreen.gameObject.SetActive(false);
        // 3. 몬스터 등장
        yield return StartCoroutine(FadeInMonster_Select());
    }

    IEnumerator FadeSequenceNextStage()
    {
        if (enemy1Active)
        {
            StartCoroutine(FadeoutMonster_enemy1(enemy1));
        }
        else
            StartCoroutine(FadeoutMonster());

        yield return new WaitForSeconds(4f);
        blackScreen.gameObject.SetActive(true);
        yield return StartCoroutine(FadeInImage(blackScreen));//검은화면으로 페이드 인

        yield return new WaitForSeconds(3f);
        blackScreenRectTransform.offsetMin = new Vector2(0, 0);//원래 화면 기본으로 체인지
        blackScreenRectTransform.offsetMax = new Vector2(0, 0);//원래 화면 기본으로 체인지

        yield return StartCoroutine(FadeImage(blackScreen));//검은화면 페이드 아웃
        blackScreen.gameObject.SetActive(false);
        yield return StartCoroutine(FadeInMonster_Select());//몬스터 등장
    }

    IEnumerator FadeSequenceDead()
    {
        yield return StartCoroutine(PlayerUIClose());//플레이어 UI페이드 아웃
        blackScreen.gameObject.SetActive(true);
        yield return StartCoroutine(FadeInImage(blackScreen));//검은화면으로 페이드 인
        yield return StartCoroutine(FadeInText(DeadText));//글자 생성(페이드 인)
    }

    IEnumerator FadeText(TextMeshProUGUI tmp)
    {
        float t = 0;
        Color c = tmp.color;

        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / fadeTime);
            tmp.color = new Color(c.r, c.g, c.b, alpha);
            yield return null;
        }

        tmp.color = new Color(c.r, c.g, c.b, 0f);
    }
    IEnumerator FadeImage(Image img)
    {
        float t = 0;
        Color c = img.color;

        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / fadeTime);
            img.color = new Color(c.r, c.g, c.b, alpha);
            yield return null;
        }

        img.color = new Color(c.r, c.g, c.b, 0f);
    }

    IEnumerator FadeInMonster_Select()
    {
        int rand = Random.Range(1, 6);
        switch (rand)
        {
            case 1:
                enemy1Active = true;
                StartCoroutine(FadeInMonster_Create_enemy1(enemy1));
                break;
            case 2:
                StartCoroutine(FadeInMonster_Create(enemyPrefabs[0]));
                break;
            case 3:
                StartCoroutine(FadeInMonster_Create(enemyPrefabs[1]));
                break;
            case 4:
                StartCoroutine(FadeInMonster_Create(enemyPrefabs[2]));
                break;
            case 5:
                StartCoroutine(FadeInMonster_Create(enemyPrefabs[3]));
                break;
        }
        yield return new WaitForSeconds(2f);
    }

    IEnumerator FadeInMonster_Create(SpriteRenderer sp)
    {
        float t = 0;
        sp.gameObject.SetActive(true);
        Color c = sp.color;
        float red = c.r;
        float green = c.g;
        float blue = c.b;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, t / fadeTime);
            sp.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        t = 0;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float color = Mathf.Lerp(0f, 1f, t / fadeTime);
            sp.color = new Color(color, color, color);
            yield return null;
        }
        StartCoroutine(PlayerUIOpen());
    }

    IEnumerator FadeoutMonster()
    {
        float t = 0;
        while(t < fadeTime)
        {
            t += Time.deltaTime;
            float color = Mathf.Lerp(1f, 0f, t / fadeTime);
            enemyPrefabs[0].color = new Color(color, color, color);
            enemyPrefabs[1].color = new Color(color, color, color);
            enemyPrefabs[2].color = new Color(color, color, color);
            enemyPrefabs[3].color = new Color(color, color, color);
            yield return null;
        }
        t = 0;
        while(t < fadeTime)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / fadeTime);
            enemyPrefabs[0].color = new Color(0, 0, 0, alpha);
            enemyPrefabs[1].color = new Color(0, 0, 0, alpha);
            enemyPrefabs[2].color = new Color(0, 0, 0, alpha);
            enemyPrefabs[3].color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        enemyPrefabs[0].gameObject.SetActive(false);
        enemyPrefabs[1].gameObject.SetActive(false);
        enemyPrefabs[2].gameObject.SetActive(false);
        enemyPrefabs[3].gameObject.SetActive(false);
        yield return StartCoroutine(PlayerUIClose());//플레이어 UI페이드 인
    }

    IEnumerator FadeInMonster_Create_enemy1(SpriteRenderer[] sp)
    {
        float t = 0;
        sp[0].gameObject.SetActive(enemy1Active);
        Color c = sp[0].color;
        float red = c.r;
        float green = c.g;
        float blue = c.b;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, t / fadeTime);
            sp[0].color = new Color(0, 0, 0, alpha);
            sp[1].color = new Color(0, 0, 0, alpha);
            sp[2].color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        t = 0;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float color = Mathf.Lerp(0f, 1f, t / fadeTime);
            sp[0].color = new Color(color, color, color);
            sp[1].color = new Color(color, color, color);
            sp[2].color = new Color(color, color, color);
            yield return null;
        }
        StartCoroutine(PlayerUIOpen());

    }

    IEnumerator FadeoutMonster_enemy1(SpriteRenderer[] sp)
    {
        float t = 0;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float color = Mathf.Lerp(1f, 0f, t / fadeTime);
            sp[0].color = new Color(color, color, color);
            sp[1].color = new Color(color, color, color);
            sp[2].color = new Color(color, color, color);
            yield return null;
        }
        t = 0;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / fadeTime);
            sp[0].color = new Color(0, 0, 0, alpha);
            sp[1].color = new Color(0, 0, 0, alpha);
            sp[2].color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        sp[0].gameObject.SetActive(enemy1Active);
        yield return StartCoroutine(PlayerUIClose());//플레이어 UI페이드 인
    }

    IEnumerator PlayerUIOpen()
    {
        float fadeTime = 2.0f;
        float t = 0;
        UnityEngine.Debug.Log("실행됨");

        while (t < fadeTime)
        {
            t += Time.deltaTime;
            PlayerUI.transform.position = Vector3.Lerp(new Vector3(0, PlayerUITransformY, 0), new Vector3(0, 0, 0),t/fadeTime);
            yield return null;
        }
        statusWindow.SetActive(true);
    }


    public IEnumerator PlayerUIClose()//player가 이겼을때 작동
    {
        float fadeTime = 2.0f;
        float t = 0;
        UnityEngine.Debug.Log("실행됨");

        while (t < fadeTime)
        {
            t += Time.deltaTime;
            PlayerUI.transform.position = Vector3.Lerp(new Vector3(0, 0, 0), new Vector3(0, PlayerUITransformY, 0), t / fadeTime);
            yield return null;
        }
        statusWindow.SetActive(false);
        UnityEngine.Debug.Log("UI열림");
        yield return StartCoroutine(ImageExpand(MainImage));//화면 확대로 들어간다
    }

    IEnumerator FadeInImage(Image img)
    {
        float t = 0;
        Color c = img.color;

        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, t / fadeTime);
            img.color = new Color(c.r, c.g, c.b, alpha);
            yield return null;
        }

        img.color = new Color(c.r, c.g, c.b, 1f);
    }

    IEnumerator ImageExpand(Image img)
    {//-1021.25
        float t = 0;

        while(t < 4)
        {
            t += Time.deltaTime;
            float widthAndheight = Mathf.Lerp(0f, -1021.25f, t / 4);
            blackScreenRectTransform.offsetMin = new Vector2(widthAndheight, widthAndheight);
            blackScreenRectTransform.offsetMax = new Vector2(-widthAndheight, -widthAndheight);
            yield return null;
        }
    }

    IEnumerator FadeInText(TextMeshProUGUI tmp)
    {
        DeadTextObject.SetActive(true);
        tmp.text = "사망하셨습니다";
        float t = 0;
        Color c = tmp.color;
        c = Color.red;

        while (t < fadeTime)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, t / fadeTime);
            tmp.color = new Color(c.r, c.g, c.b, alpha);
            yield return null;
        }

        tmp.color = new Color(c.r, c.g, c.b, 1f);

        yield return new WaitForSeconds(5f);
        Application.Quit();
        UnityEngine.Debug.Log("게임 종료");
    }
}