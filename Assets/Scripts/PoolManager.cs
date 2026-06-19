using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    // Singleton yapýsý: Diðer scriptlerin bu havuza kolayca ulaþmasýný saðlar
    public static PoolManager Instance;

    [Header("Pool Settings")]
    public GameObject bulletPrefab; // Havuza atýlacak kalýp
    public int poolSize = 20;       // Havuzun kapasitesi

    // Mermileri tutacaðýmýz C# Kuyruk (Queue) yapýsý
    private Queue<GameObject> bulletPool = new Queue<GameObject>();

    private void Awake()
    {
        Instance = this; // Singleton atamasý
    }

    private void Start()
    {
        // Oyun baþlamadan önce mermileri üretip havuza atýyoruz
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(bulletPrefab);
            obj.SetActive(false); // Görünmez yap
            bulletPool.Enqueue(obj); // Kuyruða ekle
        }
    }

    // Silah ateþlendiðinde havuzdan mermi çekecek olan fonksiyon
    public GameObject GetBullet()
    {
        if (bulletPool.Count > 0)
        {
            GameObject obj = bulletPool.Dequeue(); // Kuyruktan çýkar
            obj.SetActive(true); // Görünür yap
            return obj;
        }

        // Eðer havuzda mermi kalmadýysa, istisnai olarak yeni bir tane üret
        GameObject newObj = Instantiate(bulletPrefab);
        return newObj;
    }

    // Mermi iþi bitince (örneðin duvara çarpýnca) havuza geri dönecek
    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false); // Tekrar görünmez yap
        bulletPool.Enqueue(obj); // Kuyruðun sonuna tekrar ekle
    }
}