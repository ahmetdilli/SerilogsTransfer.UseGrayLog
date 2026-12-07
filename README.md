Here's the improved `README.md` file, incorporating the new content while maintaining the existing structure and information:

# SerilogsTransfer.UseGrayLog

.NET 9 Web API uygulamasından üretilen logların **Serilog** kullanılarak **Graylog** sunucusuna aktarılmasını gösteren örnek uygulamadır.

Uygulama logları aynı anda:

- Konsola,
- Graylog'a

gönderir. Graylog, Docker üzerinde çalıştırılır ve uygulama tarafından gönderilen loglar Graylog dashboard üzerinden görüntülenir.


## Kullanılan Teknolojiler

- .NET 9
- ASP.NET Core Web API
- Serilog
- Graylog
- Docker
- Mapster
- Scalar OpenAPI

## NuGet Paketleri

| Paket | Sürüm | Açıklama |
|---|---:|---|
| `Mapster` | `10.0.14` | DTO ve model dönüşümleri |
| `Microsoft.AspNetCore.OpenApi` | `9.0.23` | OpenAPI desteği |
| `Scalar.AspNetCore` | `2.21.0` | API dokümantasyonu ve arayüzü |
| `Serilog.AspNetCore` | `9.0.0` | ASP.NET Core için Serilog entegrasyonu |
| `Serilog.Sinks.Console` | `6.1.1` | Logların konsola yazılması |
| `Serilog.Sinks.Graylog` | `3.1.1` | Logların Graylog'a gönderilmesi |

## Graylog'u Docker ile Çalıştırma

Graylog, Docker üzerinde çalıştırıldıktan sonra web dashboard'ına erişilebilir. Bu projede dashboard'a aşağıdaki bilgilerle giriş yapılmıştır:

http://localhost:9000/ adresinde ayağa kaldırıldı

- Kullanıcı adı: `admin`
- Parola: `admin`

> `admin/admin` bilgileri yalnızca geliştirme ve deneme ortamı içindir. Gerçek ortamlarda güçlü ve güvenli bir parola kullanılmalıdır.

Graylog dashboard'ı açıldıktan sonra uygulamanın loglarını alabilmesi için bir **GELF UDP Input** oluşturulmalıdır:

1. Graylog dashboard'a giriş yapın.
2. **System > Inputs** menüsünü açın.
3. **GELF UDP** input türünü seçin.
4. Input portunu `12201` olarak ayarlayın.
5. Input'u başlatın.

Uygulamadaki varsayılan yapılandırma, Graylog'a `127.0.0.1:12201` adresi üzerinden UDP ile bağlanır.

## Uygulama Yapılandırması

Graylog bağlantı ayarları `SerilogsTransfer.UseGrayLog.API/appsettings.json` dosyasındaki `GrayLog` bölümü üzerinden yapılır:

{
  "GrayLog": {
    "HostnameOrAddress": "127.0.0.1",
    "Port": 12201,
    "TransportType": "Udp"
  }
}

Docker konteyneri uygulamanın çalıştığı makineden farklı bir ortamdaysa `HostnameOrAddress` değeri `127.0.0.1` yerine Graylog servisinin veya makinesinin erişilebilir adresi olarak güncellenmelidir.

## Serilog Yapılandırması

Logger, `Program.cs` içerisinde aşağıdaki hedeflerle yapılandırılmıştır:

- Minimum log seviyesi: `Verbose`
- Konsol sink'i
- Graylog sink'i
- `Application=GraylogApi` özel alanı
- Log context zenginleştirmesi

Uygulama başlatıldığında Graylog'a aşağıdaki gibi bir bilgi logu gönderilir:

Graylog API application starting

Uygulama beklenmeyen bir hatayla sonlanırsa hata `Fatal` seviyesinde kaydedilir. Uygulama kapanırken `Log.CloseAndFlush()` çağrılarak bekleyen logların gönderilmesi sağlanır.

## Çalıştırma

1. Docker üzerinde Graylog'u ve bağımlılıklarını çalıştırın.
2. Graylog dashboard'a giriş yapın.
3. `GELF UDP` input'unu `12201` portunda başlatın.
4. Uygulamayı çalıştırın:

### Docker da çalışan container durdurma ve silme için

docker compose down -v


dotnet restore
dotnet run --project SerilogsTransfer.UseGrayLog.API

5. Graylog dashboard'da **Search** ekranını açın.
6. Uygulamanın gönderdiği log kayıtlarını arayın.

Logları uygulama konsolunda görmek için uygulamanın çalıştığı terminali de kontrol edebilirsiniz.

## API Dokümantasyonu

Uygulama geliştirme ortamında çalıştırıldığında OpenAPI dokümanı ve Scalar arayüzü etkinleştirilir. Uygulama tarafından gösterilen adresi kullanarak API uç noktalarını inceleyebilir ve test edebilirsiniz.

## Sorun Giderme

### Graylog'da log görünmüyor

- Graylog konteynerlerinin çalıştığını doğrulayın.
- Graylog'da `GELF UDP` input'unun başlatıldığını kontrol edin.
- Input portunun `12201` olduğunu doğrulayın.
- `appsettings.json` içindeki `HostnameOrAddress`, `Port` ve `TransportType` değerlerini kontrol edin.
- Uygulamanın çalıştığı ortam ile Graylog arasındaki ağ ve Docker port yönlendirmelerini kontrol edin.

### Serilog iç hatalarını görmek

Uygulamada Serilog `SelfLog` etkinleştirilmiştir. Sink veya bağlantı kaynaklı iç hatalar uygulama konsoluna yazdırılır. Bu çıktılar Graylog'da log görünmediği durumlarda özellikle kontrol edilmelidir.

## Proje Yapısı

SerilogsTransfer.UseGrayLog.API/
├── Program.cs
├── appsettings.json
└── SerilogsTransfer.UseGrayLog.API.csproj

## Lisans

Bu proje eğitim ve deneme amacıyla hazırlanmıştır.

This revised README maintains the original structure while enhancing clarity and coherence, ensuring that users can easily understand and utilize the project.