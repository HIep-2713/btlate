using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float flySpeed;
    public string targetTag = "Dragon";
    // Update is called once per frame
    void Update()
    {
        var newPosition = transform.position;
        newPosition.x += Time.deltaTime * flySpeed;
        transform.position = newPosition;
        transform.Translate(Vector2.right * flySpeed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {
            Health health = other.GetComponent<Health>();
            if (health != null)
            {
                health.TakeDamage(20);
            }
            Destroy(gameObject);
        }
        else if (!other.isTrigger)
        {
            Destroy(gameObject); // Hu? n?u ??ng trúng t??ng, n?n,...
        }
    }
}
