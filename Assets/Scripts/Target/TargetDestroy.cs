using UnityEngine;

public class TargetDestroy : MonoBehaviour
{
    TargetScore score;
    Spawner spawn;
    PowerUpDropper dropper;

    void Start()
    {
        score = GetComponent<TargetScore>();
        spawn = GetComponentInParent<Spawner>();
        dropper = GetComponentInParent<PowerUpDropper>();
    }

    public void GetScore()
    {
        score.UpdateScore();
        destoryTarget();
    }

    public void destoryTarget()
    {
        spawn.manager.hitScore += 1f;
        spawn.manager.UpdateHits();
        dropper.DropChance();
        Destroy(this.gameObject);
    }
}
