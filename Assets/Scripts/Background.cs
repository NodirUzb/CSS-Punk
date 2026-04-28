using UnityEngine;

public class Background : MonoBehaviour
{
    public GameObject[] sprites;
    public int count;

    public float Build()
    {
        if (sprites.Length == 0) return 0;

        float totalWidth = 0;

        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, sprites.Length);

            GameObject obj = Instantiate(sprites[index], transform);

            float width = obj.GetComponent<SpriteRenderer>().bounds.size.x;

            obj.transform.localPosition = new Vector3(totalWidth + width / 2f, 0, 0);

            totalWidth += width;
        }

        return totalWidth;
    }
}