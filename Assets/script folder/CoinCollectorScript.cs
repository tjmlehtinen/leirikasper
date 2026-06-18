using UnityEngine;

public class CoinCollectorScript : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collider)
    {
        Debug.Log("kolikko kerätty!");
        Destroy(gameObject);
    }
}