using System.Diagnostics.CodeAnalysis;
using UnityEngine;

public class falling : MonoBehaviour
{
    public  Rigidbody2D trapobj;

  private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            trapobj.bodyType= RigidbodyType2D.Dynamic;
        }
    }
}
