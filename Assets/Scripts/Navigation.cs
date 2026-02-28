using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Navigation : MonoBehaviour
{
    public GameObject homeScreen;
    public GameObject gamesScreen;
    public GameObject libraryScreen;
    public GameObject profileScreen;

    public Image homeIcon;
    public Image gamesIcon;
    public Image libraryIcon;
    public Image profileIcon;

    public RectTransform indicator;

    public float moveSpeed = 10f; // скорость плавного движения

    public void OpenHome()
    {
        homeScreen.SetActive(true);
        gamesScreen.SetActive(false);
        libraryScreen.SetActive(false);
        profileScreen.SetActive(false);

        homeIcon.color = Color.gray;
        gamesIcon.color = Color.white;
        libraryIcon.color = Color.white;
        profileIcon.color = Color.white;

        // Запускаем плавное движение к позиции Home
        StopAllCoroutines();
        StartCoroutine(MoveIndicator(indicator.position, homeIcon.transform.position));
    }

    public void OpenGames()
    {
        homeScreen.SetActive(false);
        gamesScreen.SetActive(true);
        libraryScreen.SetActive(false);
        profileScreen.SetActive(false);

        homeIcon.color = Color.white;
        gamesIcon.color = Color.gray;
        libraryIcon.color = Color.white;
        profileIcon.color = Color.white;

        // Запускаем плавное движение к позиции Games
        StopAllCoroutines();
        StartCoroutine(MoveIndicator(indicator.position, gamesIcon.transform.position));
    }

    public void OpenLibrary()
    {
        homeScreen.SetActive(false);
        gamesScreen.SetActive(false);
        libraryScreen.SetActive(true);
        profileScreen.SetActive(false);

        homeIcon.color = Color.white;
        gamesIcon.color = Color.white;
        libraryIcon.color = Color.gray;
        profileIcon.color = Color.white;


      
        StopAllCoroutines();
        StartCoroutine(MoveIndicator(indicator.position, libraryIcon.transform.position));
    }

    public void OpenProfile()
    {
        homeScreen.SetActive(false);
        gamesScreen.SetActive(false);
        libraryScreen.SetActive(false);
        profileScreen.SetActive(true);

        homeIcon.color = Color.white;
        gamesIcon.color = Color.white;
        libraryIcon.color = Color.white;
        profileIcon.color = Color.gray;

       
        StopAllCoroutines();
        StartCoroutine(MoveIndicator(indicator.position, profileIcon.transform.position));
    }
    // Корутина для плавного движения индикатора
    private IEnumerator MoveIndicator(Vector3 startPos, Vector3 targetPos)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * moveSpeed;
            indicator.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }
        indicator.position = targetPos; // точно ставим в конец
    }
}