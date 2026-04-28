using UnityEngine;
using System.Collections.Generic;

public class SkySpawner : MonoBehaviour
{
    public GameObject[] skyPrefabs; // 0 = обычное, 1 = луна

    public void Build(float totalWidth, float zPosition, float yOffset)
    {
        if (skyPrefabs == null || skyPrefabs.Length < 2) return;

        float tileWidth = skyPrefabs[0].GetComponent<SpriteRenderer>().bounds.size.x;
        float targetWidth = totalWidth * 1.5f;
        float offsetX = -(targetWidth - totalWidth) / 2f;

        // создаём контейнер
        GameObject container = new GameObject("SkyLayer");

        // создаём шаблон: 3 обычных + 1 луна
        List<int> pattern = new List<int>();
        while (pattern.Count * tileWidth < targetWidth)
        {
            pattern.Add(0);
            pattern.Add(0);
            pattern.Add(0);
            pattern.Add(0);
            pattern.Add(0);
            pattern.Add(1);
        }

        float currentX = 0;
        foreach (int type in pattern)
        {
            if (currentX >= targetWidth) break;

            GameObject obj = Instantiate(
                skyPrefabs[type],
                new Vector3(currentX + tileWidth / 2f + offsetX, yOffset, zPosition),
                Quaternion.identity
            );

            obj.transform.parent = container.transform; // привязываем к контейнеру
            currentX += tileWidth;
        }
    }
}