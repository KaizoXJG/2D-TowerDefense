using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] GridManager gridManager;
    List<Vector3Int> path;
    [SerializeField] Tilemap pathTileMap;
    Vector3Int basePos;
    int currentPathIndex = 0;
    float speed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        basePos = gridManager.basePos;
        RecalculatePath();
        
    }

    // Update is called once per frame
    void Update()
    {

        if(currentPathIndex < path.Count && pathTileMap.WorldToCell(transform.position) != basePos)
        {   Vector3 target = pathTileMap.GetCellCenterWorld(path[currentPathIndex]);
            transform.position =Vector3.MoveTowards(transform.position, target ,speed * Time.deltaTime);
            if( Vector3.Distance(transform.position,target) < 0.01f)
            {
                
                currentPathIndex++;
            }
        }
    }
    void RecalculatePath()
    {
        Vector3Int currentCell = pathTileMap.WorldToCell(transform.position);

        path = gridManager.BFS(currentCell, basePos);
    }
}
