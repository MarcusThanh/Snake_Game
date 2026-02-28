using UnityEngine;

public class SpawnApple : MonoBehaviour
{
    private GameObject[,] TileArray = TileBoard.TileArray;
     
    public GameObject ApplePrefab;

    private Vector2Int CoordinateGenerate()
    {
        Vector2Int spawn_cor = new Vector2Int();

        for (int i = 0; i < 200; i++)
        {
            int ran_width = Random.Range(0, TileArray.GetLength(0));
            int ran_height = Random.Range(0, TileArray.GetLength(1));

            spawn_cor = new Vector2Int(ran_width, ran_height);

            if (Player.List_PlayerTileLocator.Contains(spawn_cor))
                continue;

            return spawn_cor;
        }

        return spawn_cor;
    }

    public void Spawn()
    {
        Vector2Int coordinate = CoordinateGenerate();
        
        GameObject Apple = Instantiate(ApplePrefab, TileArray[coordinate.x, coordinate.y].transform.position, Quaternion.identity);
        Apple.name = "Food";
    }

    private void Start()
    {
        TileArray = TileBoard.TileArray;
        Spawn();
    }

}