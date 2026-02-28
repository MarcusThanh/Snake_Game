using UnityEngine;

public class PlayerColldeScript : MonoBehaviour
{
    SpawnApple spawner;
    Player player;

    private void Awake()
    {
        GameObject playerspawner = GameObject.Find("PlayerSpawner");
        player = playerspawner.GetComponent<Player>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawner = GameObject.Find("AppleSpawner").GetComponent<SpawnApple>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Apple"))
        {
            spawner.Spawn();
            Destroy(collision.transform.parent.gameObject);
            player.AddBody();
        }
    }
}
