using UnityEngine;

public class DebriContoller : MonoBehaviour
{
    public MiniGame2Manager manager;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.transform.CompareTag("Player"))
        {
            manager.TakeDamage();
            Debug.Log("Hit");
            Destroy(gameObject);
        }
    }
    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
