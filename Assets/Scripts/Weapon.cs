using UnityEngine;

public class Weapon : MonoBehaviour
{
    [Header("Weapon Settings")]
    public Transform firePoint; // Merminin çýkýþ yapacaðý nokta

    private void Update()
    {
        // Farenin sol tuþuna týklandýðýnda (veya ekrana dokunulduðunda)
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        // 1. Havuzdan sýradaki mermiyi (inaktif olaný) çaðýr
        GameObject bullet = PoolManager.Instance.GetBullet();

        // 2. Merminin pozisyonunu ve yönünü silahýn ucuna eþitle
        if (bullet != null)
        {
            bullet.transform.position = firePoint.position;
            bullet.transform.rotation = firePoint.rotation;

            // (Mermi zaten GetBullet fonksiyonu içinde aktif hale getiriliyor)
        }
    }
}