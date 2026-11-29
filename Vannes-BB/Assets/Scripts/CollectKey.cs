using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectKey : MonoBehaviour
{
    public bool collected = false;
    public Transform player;
    void Start()
    {
        collected = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (collected && Vector2.Distance(transform.position, player.position) >= 1f)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.position, 0.1f);
            transform.position = new Vector3(transform.position.x, transform.position.y, 1);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !collected)
        {
            collected = true;
            collision.gameObject.GetComponent<PlayerMove>().collected = this.gameObject;
            player = collision.transform;
        }
    }
}
