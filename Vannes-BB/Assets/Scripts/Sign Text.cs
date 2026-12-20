using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SignText : MonoBehaviour
{
    public GameObject canvas;
    public GameObject label;
    public GameObject interact;
    public bool inRange;
    void Start()
    {
        canvas.SetActive(false);
        label.SetActive(true);
        interact.SetActive(false);
    }
    private void Update()
    {
        if (inRange && Input.GetKeyDown(KeyCode.DownArrow))
        {

            label.SetActive(false);
            interact.SetActive(true);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            canvas.SetActive(true);
            inRange=true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {

        canvas.SetActive(false);
        label.SetActive(true);
        interact.SetActive(false);
        inRange = false;
    }
}
