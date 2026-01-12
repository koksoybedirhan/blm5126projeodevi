🛒 Mikroservis Tabanlı E-Ticaret Platformu 

!!!Projenin frontend dosyaları github kaynaklı hata yüzünden açılmamaktadır. Linke tıklayarak frontendi inceleyebilirsiniz!!!<br>
https://drive.google.com/drive/folders/1uk2f0AdppZBEHNJ6q2qVIGAEXomYxTji?usp=drive_link<br><br>

Bu proje, modern ileri yazılım mimarisi prensipleri doğrultusunda geliştirilmiş, ölçeklenebilir ve bağımsız servislerden oluşan bir e-ticaret çözümüdür. <br> Her bir mikroservis kendi veri tabanından ve iş mantığından sorumlu olup, sistem genelinde veri izolasyonu ve yüksek dayanıklılık hedeflenmiştir. <br><br>

--------------------------------------------------------------------------------
🛠️ Teknoloji Yığını 
• API Gateway: YARP (Yet Another Reverse Proxy) altyapısı ile merkezi trafik yönetimi sağlanmaktadır. <br>
• Kimlik Doğrulama: Güvenlik katmanı olarak JWT (JSON Web Token) Bearer şeması kullanılmaktadır. <br>
• Veri Katmanı: Servis bazlı veri tabanı (Database-per-Service) yaklaşımı ile SQL Server, MongoDB ve PostgreSQL sistemleri entegre edilmiştir. <br>
• İletişim: Mikroservisler arası senkron veri transferi HttpClient protokolü üzerinden yürütülmektedir. <br><br>

--------------------------------------------------------------------------------
📊 Sistem Tasarımı ve Modelleme 
Projenin analiz ve tasarım süreçleri, sistemin hem statik yapısını hem de dinamik akışlarını kapsayacak şekilde temel diyagramlar üzerinden kurgulanmıştır. <br> Tüm görseller /images klasörü altında yer almaktadır. <br><br>
1. Kullanım Senaryosu Diyagramı (Use Case Diagram) 
<img src="Rapor/usecase.png" width="800"> <br>
• Açıklama: Sistemin işlevsel gereksinimlerini aktör bazlı olarak temsil eder. <br>
• Detay: Müşteri aktörünün ürünleri görüntüleme, sepet oluşturma ve sipariş verme gibi eylemleri ile sistemin bu taleplere verdiği karşılıklar görselleştirilmiştir. <br><br>
2. Kavramsal Sınıf Diyagramı (Conceptual Class Diagram) 
<img src="Rapor/kavramsalsinifdiyagrami.png" width="800"> <br>
• Açıklama: Sistemin statik veri yapısını ve nesneler arasındaki kavramsal ilişkileri gösterir. <br>
• Kısıtlar (OCL): Ürün stoğunun asla negatif değer alamayacağı (context Product inv: self.stock >= 0) gibi kritik iş kuralları bu modelde tanımlanmıştır. <br><br>
3. Ardışıl Diyagram (Sequence Diagram) 
<img src="Rapor/ardisildiyagram.png" width="800"> <br>
• Açıklama: Belirli bir senaryonun (örneğin sipariş oluşturma) servisler arasında hangi mesaj trafiği ile gerçekleştiğini açıklar. <br>
• Akış: İstemciden gelen talebin Gateway üzerinden geçerek ShoppingCart, Products ve Orders servisleri arasında nasıl koordine edildiği adım adım resmedilmiştir. <br><br>
4. Mimari Tasarım Diyagramı (Deployment Diagram) 
<img src="Rapor/deployment.png" width="800"> <br>
• Açıklama: Sistemin fiziksel dağıtımını, kullanılan teknolojileri ve servislerin barındırılma yapısını gösterir. <br>
• Mimari: API Gateway (YARP) üzerinden yönlendirilen taleplerin; Products (SQL Server), Orders (MongoDB) ve diğer servislerin (PostgreSQL) bağımsız veri tabanı mimarisiyle nasıl çalıştığı modellenmiştir. <br><br>