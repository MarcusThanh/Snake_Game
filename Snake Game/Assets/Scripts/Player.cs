using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class Player : MonoBehaviour
{
    private GameObject[,] TileArray ;
    public GameObject Body;
    public GameObject Head;
    public GameObject Tail;
    float timer = 0f;

    public int score = 0;
    private Vector2Int dir = Vector2Int.up;
    
    [SerializeField] private float speed = 100f;
    public static List<Vector2Int> List_PlayerTileLocator = new List<Vector2Int>();
    public static List<Transform> List_PlayerTransform = new List<Transform>();
    public static List<bool> List_isRotate = new List<bool>();
    private List<Vector3> targetWorldPositions = new List<Vector3>();
    private bool isMoving = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void IncreaseScore()
    {
        Debug.Log("score Increase");
    }
    public void AddBody()
    {

        int tailIndex = List_PlayerTransform.Count - 1;
        Vector2Int tailPos = List_PlayerTileLocator[tailIndex];

        Destroy(List_PlayerTransform[tailIndex].gameObject);

        GameObject newBody = Instantiate(
            Body,
            TileArray[tailPos.x, tailPos.y].transform.position,
            Quaternion.identity
        );

        List_PlayerTransform[tailIndex] = newBody.transform;

        GameObject newTail = Instantiate(
            Tail,
            TileArray[tailPos.x, tailPos.y].transform.position,
            Quaternion.identity
        );

        List_PlayerTransform.Add(newTail.transform);
        List_PlayerTileLocator.Add(tailPos);
        List_isRotate.Add(false);

        targetWorldPositions.Add(TileArray[tailPos.x, tailPos.y].transform.position);

    }
    
    

    private void UpdateRotation()
    {
        // HEAD
        Vector2Int headDir = List_PlayerTileLocator[0] - List_PlayerTileLocator[1];
        RotatePart(headDir, 0);

        // BODY
        for (int i = 1; i < List_PlayerTileLocator.Count - 1; i++)
        {
            Vector2Int bodyDir = List_PlayerTileLocator[i - 1] - List_PlayerTileLocator[i];


            RotatePart(bodyDir, i);
        }

        // TAIL
        int last = List_PlayerTileLocator.Count - 1;
        Vector2Int tailDir = List_PlayerTileLocator[last - 1] - List_PlayerTileLocator[last];
        RotatePart(tailDir, last);
    }
    public void SpawnPlayer()
    {
        GameObject PlayerHead = Instantiate(Head, TileArray[3,3].transform.position, Quaternion.identity);
        GameObject PlayerBody = Instantiate(Body, TileArray[3,2].transform.position, Quaternion.identity);
        GameObject PlayerTail = Instantiate(Tail, TileArray[3,1].transform.position, Quaternion.identity);

        
        List_PlayerTransform.Add(PlayerHead.transform);
        List_PlayerTileLocator.Add(new Vector2Int(3,3));
        List_isRotate.Add(false);

        List_PlayerTransform.Add(PlayerBody.transform);
        List_PlayerTileLocator.Add(new Vector2Int(3,2));
        List_isRotate.Add(false);

        List_PlayerTransform.Add(PlayerTail.transform);
        List_PlayerTileLocator.Add(new Vector2Int(3,1));
        List_isRotate.Add(false);

        targetWorldPositions.Clear();
        for (int i = 0; i < List_PlayerTileLocator.Count; i++)
        {
            Vector2Int pos = List_PlayerTileLocator[i];
            targetWorldPositions.Add(TileArray[pos.x, pos.y].transform.position);
        }

    }
    public void MoveSnake(Vector2Int newdir) // 1 0 ; 0 1; -1 0 ; 0 -1
    {
        // move body from back to front
        if (isMoving) return; // prevent new move while still moving

        for (int i = List_PlayerTileLocator.Count - 1; i > 0; i--)
        {
                List_PlayerTileLocator[i] = List_PlayerTileLocator[i - 1];
        }


        if (dir != newdir)
        {
            
            List_isRotate[0] = true;

        }

        List_PlayerTileLocator[0] += newdir;
        Vector2Int headPos = List_PlayerTileLocator[0];

        int width = TileArray.GetLength(0);
        int height = TileArray.GetLength(1);

        if (headPos.x >= width) headPos.x = 0;
        if (headPos.x < 0) headPos.x = width - 1;

        if (headPos.y >= height) headPos.y = 0;
        if (headPos.y < 0) headPos.y = height - 1;

        List_PlayerTileLocator[0] = headPos;

        // update targets
        for (int i = 0; i < List_PlayerTileLocator.Count; i++)
        {
            Vector2Int gridPos = List_PlayerTileLocator[i];
            targetWorldPositions[i] = TileArray[gridPos.x, gridPos.y].transform.position;
        }
        
        isMoving = true;
    }
    private void RotatePart(Vector2Int dir, int index)
    {
        if (dir == Vector2Int.up)
        {
            List_PlayerTransform[index].rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (dir == Vector2Int.right)
        {
            
            List_PlayerTransform[index].rotation = Quaternion.Euler(0, 0, -90);
            
        }
        else if (dir == Vector2Int.left)
        {
            
            List_PlayerTransform[index].rotation = Quaternion.Euler(0, 0, 90);
            
        }
        else if (dir == Vector2Int.down)
        {
            
            List_PlayerTransform[index].rotation = Quaternion.Euler(0, 0, 180);
        }
        return;
    }
    void Start()
    {
        TileArray = TileBoard.TileArray;
        if(TileArray != null)
        {
            Debug.Log("TileArray not null");
        }
        SpawnPlayer();
    }
    
    
    void Update()
    {

        if (Keyboard.current.wKey.wasPressedThisFrame && dir != Vector2Int.down && dir != Vector2Int.up) 
        {
            
            dir = Vector2Int.up;
        }
        if (Keyboard.current.dKey.wasPressedThisFrame && dir != Vector2Int.left && dir != Vector2Int.right)   
        {
            
            dir = Vector2Int.right;
        }
        if (Keyboard.current.aKey.wasPressedThisFrame && dir != Vector2Int.right && dir != Vector2Int.left)
        {
            
            dir = Vector2Int.left;
        }
        if (Keyboard.current.sKey.wasPressedThisFrame && dir != Vector2Int.up && dir !=Vector2Int.down) 
        {
            
            
            dir = Vector2Int.down;
        }
        if (!isMoving)
        {
            timer += Time.deltaTime;

            if (timer >= 0.2f) // snake speed tick
            {
                MoveSnake(dir);
                timer = 0f;
            }
        }

        if (isMoving)
        {
            bool allReached = true;
            
            for (int i = 0; i < List_PlayerTransform.Count; i++)
            {
                List_PlayerTransform[i].position = Vector3.MoveTowards(
                    List_PlayerTransform[i].position,
                    targetWorldPositions[i],
                    speed * Time.deltaTime
                );

                if (Vector3.Distance(List_PlayerTransform[i].position, targetWorldPositions[i]) > 0.001f)
                {
                    allReached = false;
                    UpdateRotation(); 
                }
                
                
            }

            if (allReached)
            {

                isMoving = false;
        
            }
        }
    }
    
}
