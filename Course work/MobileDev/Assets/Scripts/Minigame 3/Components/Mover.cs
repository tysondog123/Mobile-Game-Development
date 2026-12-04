using System.Collections;
using UnityEngine;

class Mover : Component
{
    [SerializeField]
    Vector3 direction;
    float Magnitude =1;
    private void Awake()
    {
    }
    public override int Activate()
    {
        SetDirection();
        gridManager.MoveOnGrid(transform.position + (Vector3)handDirection, (transform.position + (Vector3)handDirection) + direction);
        if (gridManager.MoveOnGrid(transform.position, transform.position + direction) == 1)
        {
            Magnitude = -Magnitude;
            SetDirection();
            if (gridManager.MoveOnGrid(transform.position, transform.position + direction) == 1)
            {
                Destroy(gameObject);
            }
        }
        return 0;
    }
    void SetDirection()
    {
        direction = new Vector2(handDirection.y * Magnitude, handDirection.x * Magnitude);
    }
}
