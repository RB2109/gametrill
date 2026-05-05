using UnityEngine;

public class Flag : MonoBehaviour
{
    public GameObject winUI;
    public Timer timer;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        timer.StopTimer();
        if(collision.gameObject.tag == "Player")
        {
            Time.timeScale = 0;
            winUI.SetActive(true);

        }
    }
}
