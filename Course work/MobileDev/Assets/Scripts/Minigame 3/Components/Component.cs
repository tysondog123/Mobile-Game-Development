using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

abstract class Component : MonoBehaviour
{
    protected GridManager gridManager;
    [SerializeField]
    string ComponentName;
    [SerializeField]
    protected Sprite sprite;
    [SerializeField]
    int UID;
    protected Vector2 handDirection = new Vector2(0f, 1f);
    int currentDir;
    protected Vector2[] handAngles = { new Vector2(0f, 1f), new Vector2(1f, 0f), new Vector2(0f, -1f), new Vector2(-1f, 0f) };
    GameObject Resource;
    int priorityOrder =0;

    private void Start()
    {
        gridManager  = FindFirstObjectByType<GridManager>();
        GetComponent<SpriteRenderer>().sprite = sprite;
        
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
    }
    public int GetUID()
    {
        return UID;
    }
    public abstract int Activate();
    public IEnumerator Flash()
    {
        yield return new WaitForSeconds(0.2f);
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if(spriteRenderer != null)
        {
            if(spriteRenderer.color == Color.white)
            {
                spriteRenderer.color = Color.blue;
                StartCoroutine(Flash());
            }
            else
            {
                spriteRenderer.color = Color.white;
            }
        }
    }
}
