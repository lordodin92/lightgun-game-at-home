using UnityEngine;

public class PowerUpDropper : MonoBehaviour
{
    [Header("Drop Chance")]
    public float minDropChanceValue;
    public float maxDropChanceValue;
    public float probabilityDropChanceValue;

    [Header("Power Up Chance")]
    public float minSpawnChanceValue;
    public float maxSpawnChanceValue;
    public float blockBusterChanceValue;
    public float piercingChanceValue;
    public float goldenPointChanceValue;
    public float unlimitedBulletsChanceValue;

    [Header("Prefabs")]
    public GameObject GoldenPointsPrefab;
    public GameObject PiercingPrefab;
    public GameObject SlowTimePrefab;
    public GameObject UnlimitedBulletsPrefab;
    public GameObject BlockerBusterPrefab;

    [Header("GameObject References")]
    public Transform spawnPoint;


    public void DropChance()
    {
        float chance = Random.Range(minDropChanceValue, maxDropChanceValue);

        if (chance == probabilityDropChanceValue)
        {
            SpawnPowerUp();
        }
    }

    public void SpawnPowerUp()
    {
        float chance = Random.Range(minSpawnChanceValue, maxSpawnChanceValue);

        if (chance > minSpawnChanceValue && chance <= blockBusterChanceValue)
        {
            Instantiate(BlockerBusterPrefab, spawnPoint.position, spawnPoint.rotation);
        }
        else if (chance > blockBusterChanceValue && chance <= piercingChanceValue)
        {
            Instantiate(PiercingPrefab, spawnPoint.position, spawnPoint.rotation);
        }
        else if (chance > piercingChanceValue && chance <= goldenPointChanceValue)
        {
            Instantiate(GoldenPointsPrefab, spawnPoint.position, spawnPoint.rotation);
        }
        else if (chance > goldenPointChanceValue && chance <= unlimitedBulletsChanceValue)
        {
            Instantiate(UnlimitedBulletsPrefab, spawnPoint.position, spawnPoint.rotation);
        }
        else if (chance > unlimitedBulletsChanceValue && chance <= maxSpawnChanceValue)
        {
            Instantiate(SlowTimePrefab, spawnPoint.position, spawnPoint.rotation);
        }
    }
}
