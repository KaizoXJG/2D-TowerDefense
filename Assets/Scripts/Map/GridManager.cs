using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    [SerializeField] public Vector3Int start , basePos;
    [SerializeField] private Tilemap path;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    [ContextMenu("Test Neighbours")]
    private void Test()
    {
        List<Vector3Int> list = BFS(start , basePos);
        foreach(Vector3Int v in list)
        {
            Debug.Log(v+" " + list.IndexOf(v));
        }
    }

    
    public bool IsWalkable(Vector3Int cell)
    {
        if(path != null)
        {
            if (path.GetTile(cell) != null)
            {
                return true;
            }
            
        }
        return false;  
    }
    public List<Vector3Int> GetWalkableNeighbours(Vector3Int cell)
    {
        List<Vector3Int>  neighbours = new List<Vector3Int>();
        Vector3Int[] direction = new Vector3Int[] { new(1, 0, 0), new(-1, 0, 0), new(0, 1, 0), new(0, -1, 0) }; //direction is fixed
        foreach(Vector3Int directionInt in direction)
        {
            Vector3Int neighbourCell = cell + directionInt;
            if (IsWalkable(neighbourCell))
            {
                neighbours.Add(neighbourCell);
            }
        }
        return neighbours;
    }
    public List<Vector3Int> BFS(Vector3Int start , Vector3Int destination)
    {
        Queue<Vector3Int> queue = new Queue<Vector3Int>();
        HashSet<Vector3Int> visited = new HashSet<Vector3Int>();
        Dictionary<Vector3Int,Vector3Int> cameFrom = new Dictionary<Vector3Int,Vector3Int>();
        if (!IsWalkable(start) || !IsWalkable(destination))
        {
            return new List<Vector3Int>();
        }
        queue.Enqueue(start);
        visited.Add(start);
        while(queue.Count > 0)
        {
            Vector3Int currentCell = queue.Dequeue();
            if(currentCell == destination)
            {
                return ReconstructPath(start , destination , cameFrom);
            }
            List<Vector3Int> neighbours = GetWalkableNeighbours(currentCell); 
            foreach (Vector3Int neighbour in neighbours)
            {
                /*if (!visited.Contains(neighbour))
                {
                    queue.Enqueue(neighbour);
                    visited.Add(neighbour);
                }*/
                if (visited.Add(neighbour))
                {
                    queue.Enqueue(neighbour);
                    cameFrom[neighbour] = currentCell;
                }
            }
        }
        return new List<Vector3Int>();
    }

    List<Vector3Int> ReconstructPath(Vector3Int start , Vector3Int destination, Dictionary<Vector3Int,Vector3Int> cameFrom)
    {
        List<Vector3Int> revPath = new List<Vector3Int>();
        Vector3Int currentKey = destination;
        revPath.Add(destination);
        while(currentKey != start)
        {
            
            if(!cameFrom.TryGetValue(currentKey,out Vector3Int value))
            {
                //List<Vector3Int> noPath = new List<Vector3Int>();
                return new List<Vector3Int>();
            }
            revPath.Add(value);
            currentKey = value;
        }
        
        revPath.Reverse();
        return revPath; 
    }

}
