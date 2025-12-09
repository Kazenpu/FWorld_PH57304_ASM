using UnityEngine;

public class Hitbox : MonoBehaviour
{
    void Start()
    {
        Destroy(this.gameObject, 0.5f);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            AITarget enemy = other.GetComponent<AITarget>();
            if (enemy != null)
            {
                enemy.ApplyKnockback(transform.position);
            }
        }
    }
}