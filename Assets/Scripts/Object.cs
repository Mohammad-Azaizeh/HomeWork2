using System.Collections;
using UnityEngine;

public class Object : MonoBehaviour
{
    [Header("Asteroid Settings")]
    [SerializeField] private float destroyDelay = 0.01f;
    [SerializeField] private int scoreValue = 10;

    private bool isDestroyed = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDestroyed) return;

        if (collision.gameObject.CompareTag("Bullet"))
        {
            isDestroyed = true;

            
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(scoreValue);
            }

            
            Destroy(collision.gameObject);

            
            StartCoroutine(DelayDestruction());
        }
        
        else if (collision.gameObject.CompareTag("Player"))
        {
            isDestroyed = true;
            Destroy(gameObject);
        }
    }
    private IEnumerator DelayDestruction()
    {
        yield return new WaitForSeconds(destroyDelay);
        Destroy(gameObject);
    }
}