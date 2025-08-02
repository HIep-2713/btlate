using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int defaultHealthPoint = 100;
    private int healthPoint;

    public Animator animator;

    private bool isDead = false;

    private void Start()
    {
        healthPoint = defaultHealthPoint;
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        healthPoint -= damage;

        // G?i animation Hurt n?u còn s?ng
        if (healthPoint > 0)
        {
            animator?.SetTrigger("Hurt");
        }
        else
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        if (isDead) return;
        isDead = true;

        if (gameObject.name.Contains("Knight"))
        {
            animator?.SetTrigger("DieKnight");
        }
        else if (gameObject.name.Contains("Dragon"))
        {
            animator?.SetTrigger("DieDragon");
        }
       

        Destroy(gameObject, 2f);
    }
}
