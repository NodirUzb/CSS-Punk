using UnityEngine;

public class LevelSpawners : MonoBehaviour
{
    public Background[] biomes;
    public SkySpawner skySpawner;
    public FarSpawner farSpawner;

    public float skyY = 3f;
    public float skyZ = 15f;
    public float farY = 1f;
    public float farZ = 10f;

    private void Start()
    {
        float totalWidth = 0;

        foreach (var biome in biomes)
        {
            Background b = Instantiate(biome, new Vector3(totalWidth, 0, 0), Quaternion.identity);
            totalWidth += b.Build();
        }

        skySpawner.Build(totalWidth, skyZ, skyY);

        farSpawner.Build(totalWidth, farZ, farY);
    }
}