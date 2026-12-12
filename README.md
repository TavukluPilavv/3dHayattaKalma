# 3D Hayatta Kalma

Unity 2022.3 LTS tabanlı, Android yatay ekran için deniz üzerinde hayatta kalma prototipi.

## İçerik
- Fırtınalı deniz, yağmur parçacıkları ve aralıklı şimşek ışığı.
- Açılışta batan gemi sahnesi, ardından sal üzerindeki üçüncü şahıs oynanışı.
- Prosedürel ahşap sal ve karakter prototipi; kamera takibi.
- Dokunmatik joystick, olta atma ve zamanında AL düğmeleri.
- Yüzen malzeme toplama, 15 slot envanter, açlık/susuzluk göstergeleri.
- Odun ve hurda kullanarak salı geliştirme.
- Gün/gece aydınlatma döngüsü.
- GitHub Actions üzerinden Android APK derlemesi.

## Unity projesini açma
Unity Hub ile **2022.3.62f1** sürümünü ve Android Build Support (SDK, NDK, OpenJDK) bileşenlerini kurun. Depoyu klonlayıp Unity Hub'dan açın. Unity menüsünden **3D Hayatta Kalma > Create Main Scene** seçeneği ana sahneyi üretir. Android derlemesi öncesinde de sahne otomatik hazırlanır.

## APK
GitHub Actions > **Build 3D Hayatta Kalma Android APK** iş akışını açın. Derleme için GitHub repository Settings > Secrets and variables > Actions alanına geçerli Unity Personal/Plus lisans içeriğini `UNITY_LICENSE` adıyla ekleyin. Gerekli Unity hesabı değişkenleri gerekiyorsa `UNITY_EMAIL` ve `UNITY_PASSWORD` olarak eklenir. İş akışı başarılı olduğunda `3dHayattaKalma-Android-APK` artifact'i indirilebilir.

## Görsel kalite notu
Bu depo çalıştırılabilir bir prototipin kod ve otomatik sahne üretim temelini içerir. Karakter, gemi, sal ve çevre ilk sürümde Unity primitive geometrileriyle üretilir. Gerçekçi 4K kaliteye ulaşmak için ayrıca lisanslı/özgün karakter ve çevre modelleri, PBR materyaller, animasyonlar, sesler ve optimize edilmiş su shader'ı eklenmelidir. Mobil performans cihaza göre değişir.
