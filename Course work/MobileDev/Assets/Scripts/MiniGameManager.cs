using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniGameManager : MonoBehaviour
{
    [SerializeField]
    GameObject winUI;
    [SerializeField]
    GameObject LoseUI;
    public void FinishLevel(bool win)
    {
        Handheld.Vibrate();
        if (win)
        {
            Instantiate(winUI);
        }
        else
        {
            Instantiate(LoseUI);
        }
        StartCoroutine(ReturnToMainMenu());
    }
    IEnumerator ReturnToMainMenu()
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(sceneBuildIndex: 0);
    }
}
