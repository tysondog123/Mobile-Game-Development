using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniGameManager : MonoBehaviour
{
    [SerializeField]
    GameObject winUI;
    [SerializeField]
    GameObject LoseUI;
    [SerializeField]
    AudioSource winAudio;
    [SerializeField]
    AudioSource loseAudio;
    [SerializeField]
    AudioSource Music;
    public void FinishLevel(bool win)
    {
        Handheld.Vibrate();
        if (win)
        {
            Music.Stop();
            winAudio.Play();
            Instantiate(winUI);
        }
        else
        {
            Music.Stop();
            loseAudio.Play();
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
