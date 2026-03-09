using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefabDropManager : MonoBehaviour
{
    [SerializeField] private Collider2D[] colliders;
    [SerializeField] private float radius = 15f;
    [SerializeField] private float spawnRadius = 4;

    //Static Property with backing field
    private static PrefabDropManager instance;
    public static PrefabDropManager Instance
    {
        get
        {
            if (instance == null)
                instance = FindObjectOfType<PrefabDropManager>();
            return instance;
        }
    }

    public Vector3 Spawn(Vector3 position, List<float> area)
    {
        Vector2 newPos = Vector2.zero;
        bool canSpawnHere = false;
        int safety = 0;
        Vector3 pos = Vector3.zero;

        while (!canSpawnHere)
        {
            Vector2 playerPos = position;

            if (area == null)
                newPos = Random.insideUnitCircle * 4 + playerPos;
            else
            {
                newPos = new Vector2((Random.Range(area[0], area[1])), (Random.Range(area[2], area[3])));
            }
            canSpawnHere = PreventOverlap(newPos, position);

            if (canSpawnHere)
            {
                pos = newPos;
                break;
            }

            safety++;

            if (safety > 530)
                break;
        }
        return pos;
    }

    private bool PreventOverlap(Vector3 spawnPos, Vector3 position)
    {
        colliders = Physics2D.OverlapCircleAll(position, radius);

        for (int i = 0; i < colliders.Length; i++)
        {
            Vector3 centerPoint = colliders[i].bounds.center;
            float width = colliders[i].bounds.extents.x;
            float height = colliders[i].bounds.extents.y;

            float leftExtent = centerPoint.x - width;
            float rightExtent = centerPoint.x + width;
            float lowerExtent = centerPoint.y - height;
            float upperExtent = centerPoint.y + height;

            if (spawnPos.x >= leftExtent && spawnPos.x <= rightExtent && spawnPos.y >= lowerExtent && spawnPos.y <= upperExtent)
                return false;
        }

        return true;
    }
}
