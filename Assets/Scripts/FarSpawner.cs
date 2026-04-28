using UnityEngine;

public class FarSpawner : MonoBehaviour
{
    public GameObject buildingPrefab;

    public void Build(float totalWidth, float zPosition, float yOffset)
    {
        if (buildingPrefab == null) return;

        float tileWidth = buildingPrefab.GetComponent<SpriteRenderer>().bounds.size.x;
        float targetWidth = totalWidth * 1.5f;
        float offsetX = -(targetWidth - totalWidth) / 2f;

        GameObject container = new GameObject("FarBuildingsLayer");

        float currentX = 0;
        while (currentX < targetWidth)
        {
            GameObject obj = Instantiate(
                buildingPrefab,
                new Vector3(currentX + tileWidth / 2f + offsetX, yOffset, zPosition),
                Quaternion.identity
            );

            obj.transform.parent = container.transform;
            currentX += tileWidth;
        }
    }
}