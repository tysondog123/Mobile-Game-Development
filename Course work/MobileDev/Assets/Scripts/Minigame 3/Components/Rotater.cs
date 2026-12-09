using UnityEngine;

class Rotater : Component
{
    [SerializeField]
    bool Left;
    public override int Activate()
    {
        GameObject atHand = gridManager.GetObjectAtIndex(transform.position+(Vector3)handDirection);
        if (atHand != null)
        {
            atHand.GetComponent<Component>().RoateHand(!Left);
        }
        return 0;
    }
}
