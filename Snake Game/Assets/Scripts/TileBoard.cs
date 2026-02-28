using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileBoard : MonoBehaviour
{
    public GameObject GridPrefab;
    SpriteRenderer sr;
    public float width;
    public float height;    
    public static int board_wide = 20;
    public static int board_height = 20;
    public static GameObject[,] TileArray = new GameObject[board_wide, board_height];

    GameObject SpawnTile(float x, float y)
    {
        GameObject tile = Instantiate(GridPrefab, new Vector3(x, y, -9f), Quaternion.identity);
        return tile;
    }

    void Awake()
    {
        sr = GridPrefab.GetComponent<SpriteRenderer>();
        width = sr.bounds.size.x;
        height = sr.bounds.size.y;
        // Spawn grid
        for (int x = 0; x < board_wide; x++)
        {
            for (int y = 0; y < board_height; y++)
            {
                float spawnX = x * width;
                float spawnY = y * height;
                GameObject tile = SpawnTile(spawnX, spawnY);
                tile.name = $"Tile {x}, {y}";
                TileArray[x,y] = tile;

            }
        }

        // Move camera to the middle of the grid
        float middleX = (board_wide - 1) * width / 2f;
        float middleY = (board_height - 1) * height / 2f;

        Camera.main.transform.position = new Vector3(middleX, middleY, -10f);
    }
}
