# 3D Hayatta Kalma

Unity tabanlı, Android odaklı 3. şahıs deniz hayatta kalma oyunu.

## Görsel yön
- Fırtınalı başlangıç: koyu mavi deniz, yoğun yağmur, şimşek ve batan gemi sinematiği.
- Oynanış: ahşap sal, dalgalı okyanus, gün batımı ve üçüncü şahıs kamera.
- Arayüz: solda üretim kategorileri ve tarifler, 15 slotlu envanter, altta hızlı erişim çubuğu.
- Özgün tasarım: referans görsellerin atmosferinden esinlenir; görseller ve arayüz birebir kopyalanmaz.

## İlk prototip sistemleri
- Mobil joystick hareketi için ThirdPersonRaftController.
- Salın dalgayla yüzmesi için RaftFloatMotion.
- Gün/gece aydınlatma döngüsü için DayNightCycle.
- 15 slotlu eşya envanteri, tarif tabanlı üretim ve olta ganimeti.
- Android APK GitHub Actions iş akışı.

## Unity kurulumu
Unity Hub ile **2022.3.62f1 LTS** sürümünü ve Android Build Support (SDK, NDK, OpenJDK) modüllerini kurun. Projeyi Unity Hub üzerinden bu depodan açın.

## APK oluşturma
GitHub Actions içindeki **Build 3D Hayatta Kalma Android APK** iş akışı çalıştırılır. Unity lisansı için depoda Actions secrets olarak `UNITY_LICENSE` (gerekirse `UNITY_EMAIL` ve `UNITY_PASSWORD`) tanımlanmalıdır. İş akışı başarılı olduğunda `3dHayattaKalma-Android-APK` artifact'i indirilebilir.

> Bu depo şu an oynanabilir tam oyun değil, Unity prototipinin kod ve derleme temelidir. Sahne, karakter/tekne modelleri, materyaller, sesler ve UI prefabları Unity içinde oluşturulup bağlanmalıdır.
