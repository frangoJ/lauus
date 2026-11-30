using UnityEngine;

public class Moeda : MonoBehaviour
{
    public float velocidadeRotacao = 120f;

    private void Update()
    {
        transform.Rotate(Vector3.up, velocidadeRotacao * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        RoboController robo = other.GetComponentInParent<RoboController>();
        if (robo != null)
        {
            robo.ColetarMoeda();
            Destroy(gameObject);
        }
    }
}