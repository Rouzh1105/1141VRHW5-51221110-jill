using UnityEngine;

public class CaptureController : MonoBehaviour
{
    public GameObject pokemon;
    public ParticleSystem captureEffect;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == pokemon)
        {
            captureEffect.transform.position = pokemon.transform.position;
            captureEffect.Play();

            Destroy(pokemon);    // 消失寶可夢
        }
    }
}

