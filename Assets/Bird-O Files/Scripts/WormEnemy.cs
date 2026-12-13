
using UnityEngine;

public class WormEnemy : MonoBehaviour
{
    public float hungerAmount = 10f;

    private bool eaten = false;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (eaten) return;

        HungerBar hunger = other.GetComponentInParent<HungerBar>();

        if (hunger != null)
        {
            eaten = true;

            hunger.AddHunger(hungerAmount);

            Debug.Log("Bird ate worm!");

            if (GameMangerScript.instance != null)
            {
                GameMangerScript.instance.WormDefeated();
            }

            gameObject.SetActive(false);
        }
    }
}
