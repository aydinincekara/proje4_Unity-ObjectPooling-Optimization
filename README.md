<img width="502" height="586" alt="Kayıt 2026-06-19 135225" src="https://github.com/user-attachments/assets/0e29da45-f597-4ed8-bd0f-f9f6f88ee6dc" />

# Unity - Nesne Havuzu (Object Pooling) Mimarisi ve Optimizasyon

Bu proje, Unity oyun motorunda yüksek performans gerektiren (Mobil, VR/AR vb.) platformlar için bellek sızıntılarını ve anlık donmaları (Spike) önlemek amacıyla geliştirilmiş bir **Object Pooling (Nesne Havuzu)** prototiptir.

## 🛠️ Kullanılan Teknolojiler
* **Oyun Motoru:** Unity 2022.3 LTS
* **Programlama Dili:** C# (Queue Veri Yapısı)

## 📐 Mimari Yaklaşım & Teknik Kazanımlar
* **Bellek Yönetimi (Memory Management):** Oyun sırasında sürekli olarak `Instantiate` (yaratma) ve `Destroy` (yok etme) işlemlerinin yapılması, cihazın işlemcisini yorar ve Garbage Collector'ı (Çöp Toplayıcı) tetikleyerek FPS düşüşlerine neden olur. Bu projede, objeler oyun başında bir kez yaratılır ve bir havuza (`Queue`) alınır.
* **FIFO (First In, First Out) Mantığı:** C# `Queue` (Kuyruk) koleksiyonu kullanılarak, ateş etme işlemi tetiklendiğinde havuzun en başındaki inaktif mermi çağrılır (`Dequeue`), aktif edilir ve kullanılır.
* **Geri Dönüşüm Akışı:** İşlevi biten veya yaşam süresi (LifeTime) dolan objeler sahneden silinmez (`Destroy` kullanılmaz). Bunun yerine `SetActive(false)` ile görünmez yapılarak havuzun sonuna tekrar eklenir (`Enqueue`). Bu sayede %100 performans tasarrufu ve sıfır bellek sızıntısı sağlanır.

## 🚀 Nasıl Çalışır?
1. Oyun başladığında, `PoolManager` belirlenen kapasite kadar (örn: 20 adet) mermiyi önbelleğe alır ve sahnede inaktif olarak bekletir.
2. Kullanıcı farenin sol tuşuna (veya dokunmatik ekrana) bastığında `Weapon` sınıfı havuzdan sıradaki objeyi talep eder.
3. Obje, "Center" referans noktasına konumlandırılır ve `SetActive(true)` ile görünür yapılarak ileri doğru hareket ettirilir. 1 saniye sonra obje kendini otomatik olarak tekrar havuza teslim eder.
