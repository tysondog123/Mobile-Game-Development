using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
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
<<<<<<< HEAD
    protected Vector2 handDirection = new Vector2(0f, 1f);
    int currentDir;
    protected Vector2[] handAngles = { new Vector2(0f, 1f), new Vector2(1f, 0f), new Vector2(0f, -1f), new Vector2(-1f, 0f) };
=======
<<<<<<< Updated upstream
    protected Vector2 handDirection = new Vector2(0f,1f);
>>>>>>> MG3/CourseWork
    GameObject Resource;
=======
    [SerializeField]
    protected Vector2 handDirection = new Vector2(0f, 1f);
    int currentDir;
    protected Vector2[] handAngles = { new Vector2(0f, 1f), new Vector2(1f, 0f), new Vector2(0f, -1f), new Vector2(-1f, 0f) };
>>>>>>> Stashed changes
    int priorityOrder =0;
    [SerializeField]
    public bool canBeMoved =true;

    private void Start()
    {
<<<<<<< Updated upstream
        gridManager  = FindFirstObjectByType<GridManager>();
        GetComponent<SpriteRenderer>().sprite = sprite;
<<<<<<< HEAD
        
=======
=======
        //gridManager  = FindFirstObjectByType<GridManager>();
        renderer = GetComponent<SpriteRenderer>();
        renderer.sprite = sprite;
>>>>>>> Stashed changes
>>>>>>> MG3/CourseWork
    }
    public Sprite GetSprite()
    {
        return sprite;
    }
<<<<<<< HEAD
=======
<<<<<<< Updated upstream
=======
>>>>>>> MG3/CourseWork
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
<<<<<<< HEAD
            }
=======
            } 
>>>>>>> MG3/CourseWork
            else
            {
                currentDir++;
            }
        }
        handDirection = handAngles[currentDir];
<<<<<<< HEAD
    }
=======
        transform.eulerAngles = new Vector3( 0,0,currentDir*90);
        transform.eulerAngles = new Vector3( 0,0,currentDir*90);
    }
>>>>>>> Stashed changes
>>>>>>> MG3/CourseWork
    public int GetUID()
    {
        return UID;
    }
    public abstract int Activate();
<<<<<<< HEAD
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
=======
<<<<<<< Updated upstream
=======
    public IEnumerator Flash()
    {
        yield return new WaitForSeconds(0.2f);
        if (gameObject.transform.localScale == new Vector3(1, 1, 1))
        {
            gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            Activate();
            StartCoroutine(Flash());
        }
        else
        {
            gameObject.transform.localScale = new Vector3(1, 1, 1);
        }
    }
>>>>>>> Stashed changes
>>>>>>> MG3/CourseWork
}
