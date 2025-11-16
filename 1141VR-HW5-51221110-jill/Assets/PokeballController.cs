using UnityEngine;

public class PokeballController : MonoBehaviour
{
    public float throwForce = 10f;          // 丟出去的力量
    public GameObject pokemon;              // 寶可夢物件
    public ParticleSystem captureEffect;    // 收服特效

    private Rigidbody rb;
    private bool hasHit = false;            // 是否已經碰到寶可夢

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // 讓球丟出去
        rb.AddForce(Vector3.right * throwForce, ForceMode.Impulse);

        // 避免精靈球亂旋轉
        rb.freezeRotation = true;
    }

    void Update()
    {
        // 特效要跟著球移動
        if (!hasHit && captureEffect != null)
        {
            captureEffect.transform.position = transform.position;
        }
    }

    // 當球撞到東西
    void OnCollisionEnter(Collision collision)
    {
        // 撞到寶可夢
        if (!hasHit && collision.gameObject == pokemon)
        {
            hasHit = true;

            // 播放特效（特效會在球的位置）
            captureEffect.transform.position = transform.position;
            captureEffect.Play();

            // 刪除寶可夢
            Destroy(pokemon);
        }
    }
}

