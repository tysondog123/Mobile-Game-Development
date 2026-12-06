using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

abstract class Component : MonoBehaviour
{
    public GridManager gridManager;
    [SerializeField]
    string ComponentName;
    [SerializeField]
    protected Sprite sprite;
    protected SpriteRenderer renderer;
    [SerializeField]
    int UID;
    [SerializeField]
    protected Vector2 handDirection = new Vector2(0f, 1f);
    int currentDir;
    protected Vector2[] handAngles = { new Vector2(0f, 1f), new Vector2(1f, 0f), new Vector2(0f, -1f), new Vector2(-1f, 0f) };
    public bool canBeMoved;
    public int priorityOrder =0;

    private void Start()
    {
        renderer = GetComponent<SpriteRenderer>();
        renderer.sprite = sprite;
    }
    public Sprite GetSprite()
    {
        return sprite;
    }
    public void RoateHand(bool left)
    {
        if (left)
        {
            if (currentDir - 1 <0)
            {
                currentDir = handAngles.Length - 1;
            }
            else
            {
                currentDir--;
            }
        }
        else
        {
            if ((currentDir + 1 > handAngles.Length))
            {
                currentDir =0;
            }
            else
            {
                currentDir++;
            }
        }
        handDirection = handAngles[currentDir];
        transform.eulerAngles = new Vector3(0, 0, currentDir * -90);
    }
    public void setHandDirection(Vector2 dir)
    {
        int x, y;
        x = (int)dir.x;
        y = (int)dir.y;
        switch(x,y)
        {
            default:
                currentDir = 2;
                handDirection = handAngles[2];
                break;
            case (0,1):
                currentDir = 0;
                handDirection = handAngles[0];
                break;
            case (1, 0):
                currentDir = 1;
                handDirection = handAngles[1];
                break;
            case (0, -1):
                currentDir = 2;
                handDirection = handAngles[2];
                break;
            case (-1, 0):
                currentDir = 3;
                handDirection = handAngles[3];
                break;
        }
    }
    public int GetUID()
    {
        return UID;
    }
    public abstract int Activate();
    public IEnumerator Flash(float Speed)
    {
        yield return new WaitForSeconds(Speed);
        if (gameObject.transform.localScale == new Vector3(1, 1, 1))
        {
            gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            Activate();
            StartCoroutine(Flash(Speed));
        }
        else
        {
            gameObject.transform.localScale = new Vector3(1, 1, 1);
        }
    }
}
