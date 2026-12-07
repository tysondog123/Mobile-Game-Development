using System.Collections;
using UnityEngine;

public class MiniGame2Manager : MiniGameManager
{
    [SerializeField]
    int Hp =3;
    [SerializeField]
    SpriteRenderer render;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        InputController inputController = FindFirstObjectByType<InputController>();
        inputController.manager2 = this;
        inputController.SetMiniGameState(2);
    }
    public void TakeDamage()
    {
        StartCoroutine(Flash());
        Hp--;
        if (Hp <= 0)
        {
            FinishLevel(false);
        }
    }
    IEnumerator Flash()
    {
        if(render.color == Color.white)
        {
            render.color = Color.red;
            yield return new WaitForSeconds(.5f);
            render.color = Color.white;
        }
    }
}
