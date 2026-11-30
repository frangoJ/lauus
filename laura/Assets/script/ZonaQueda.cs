using UnityEngine;

public class ZonaQueda : MonoBehaviour
{
    private bool roundEncerrado = false;

    private void OnTriggerEnter(Collider other)
    {
        if (roundEncerrado) return;

        if (other.TryGetComponent<RoboController>(out var robo))
        {
            roundEncerrado = true;
            GameManager.Instance?.RegistrarQueda(robo.playerIndex);
        }
    }
}