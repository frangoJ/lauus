using UnityEngine;

public class CameraSeguidora : MonoBehaviour
{
    public Transform alvo;
    public Vector3 offset = new Vector3(-8f, 10f, 0f);
    public float suavidade = 8f;

    private void LateUpdate()
    {
        if (alvo == null) return;

        Vector3 posicaoDesejada = alvo.position + offset;
        transform.position = Vector3.Lerp(transform.position, posicaoDesejada, suavidade * Time.deltaTime);
        transform.LookAt(alvo.position);
    }
}