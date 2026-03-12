using UnityEngine;

public class Coin : MonoBehaviour
{
    public AudioClip coinClip;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            Player player = collision.gameObject.GetComponent<Player>();
            player.coins += 1;
            player.PlaySFX(coinClip, 0.4f);

            if(player.coins == 5)
            {
                player.extraJumpValue++;
                player.coins = 0;
            }

            Destroy(gameObject);
        }
    }
}
