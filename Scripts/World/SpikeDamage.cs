using UnityEngine;

public class SpikeDamage : MonoBehaviour
{
    public int damage = 1;

    void OnCollisionEnter2D(Collision2D col)
    {
        if (!col.collider.CompareTag("Player")) return;

        var hp = col.collider.GetComponent<HealthSystem>();
        if (hp != null) hp.TakeDamage(damage);
    }
}