using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 2f; // Mermi 2 saniye uçtuktan sonra kaybolacak

    // Obje havuzdan çýkýp GÖRÜNÜR (Aktif) olduðunda çalýþýr
    private void OnEnable()
    {
        // lifeTime süresi kadar bekle, sonra Deactivate fonksiyonunu çalýþtýr
        Invoke("Deactivate", lifeTime);
    }

    private void Update()
    {
        // Mermiyi sürekli ileriye doðru hareket ettir
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void Deactivate()
    {
        // PERFORMANS SIRRI: Destroy(gameObject) YERÝNE havuza geri gönderiyoruz!
        PoolManager.Instance.ReturnToPool(gameObject);
    }

    // Obje GÖRÜNMEZ (Ýnaktif) olduðunda çalýþýr
    private void OnDisable()
    {
        // Olasý hatalarý önlemek için zamanlayýcýyý sýfýrla
        CancelInvoke();
    }
}