using UnityEngine;
public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
  [SerializeField] private float speed = 10f; 
    [SerializeField] private float lifeTime = 3f; 
    private void Start()
    {
         Destroy(gameObject, lifeTime); 
    }
    private void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime); 
    }   
}