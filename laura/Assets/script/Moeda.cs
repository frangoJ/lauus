using UnityEngine;

public class Moeda : MonoBehaviour
{
    private void Update()
    {
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<RoboController>(out var robo))
        {
            robo.ColetarMoeda();
            Destroy(gameObject);
        }
    }
}