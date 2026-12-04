using System.Collections;
using UnityEngine;

class Mover : Component
{
    [SerializeField]
    Vector3 direction;
    float Magnitude =1;
    public override int Activate()
    {

        SetDirection();
        Vector2 above = transform.position + (Vector3)handDirection;
        if (gridManager.MoveOnGrid(transform.position, transform.position + direction) == 1)
        {
            Magnitude = -Magnitude;
            SetDirection();
            if (gridManager.MoveOnGrid(transform.position, transform.position + direction) == 1)
            {
                gridManager.RemoveItemFromGrid(transform.position);
            }
        }
        gridManager.MoveOnGrid(above, above + (Vector2)direction);
        bool Reverse = handDirection.y + handDirection.x == -1 ? true : false;
        if (direction.x > 0 || direction.y > 0)
        {
            renderer.flipX = Reverse;
        }
        else
        {
            renderer.flipX = !Reverse;
        }
        return 0;
    }
    void SetDirection()
    {
        direction = new Vector2(handDirection.y * Magnitude, handDirection.x * Magnitude);
    }
}
