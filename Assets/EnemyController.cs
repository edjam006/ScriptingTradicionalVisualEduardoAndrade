using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public GameObject enemyPrefab;  
    public float respawnDelay = 1f;  
    public int points = 10;          

    private Vector3 startPosition;   

    void Start()
    {
        startPosition = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            
            Destroy(other.gameObject);

            
            GameManager.instance.AddScore(points);

            
            gameObject.SetActive(false);
            Invoke(nameof(Respawn), respawnDelay);
        }
    }

    void Respawn()
    {
        
        
        gameObject.SetActive(true);
    }
}
