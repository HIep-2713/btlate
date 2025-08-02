using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightHealth : Health
    {
    protected override void Die()
    {
        base.Die();
        Debug.Log("Player died");
    }
}


