using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JetpackUse : MonoBehaviour
{
    public float fuel;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerMove>().EquipJetpack(fuel);
            Destroy(gameObject);
        }
    }
}
