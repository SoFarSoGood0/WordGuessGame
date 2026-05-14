# WordGuessGame

WordGuessGame is a browser-based Turkish word guessing game built with ASP.NET Core Web API, Entity Framework Core, SQLite, and a lightweight HTML/CSS/JavaScript front-end.

The game uses a seeded Turkish word list. Words are grouped by difficulty, and each game session tracks lives, score, guessed words, wrong letters, and leaderboard entries.

## English

### Features

- Turkish word pool seeded from `Back-End/Data/word-seed.json`
- Difficulty-based gameplay
- Automatic lives by difficulty: easy `3`, medium `5`, hard `7`
- Single-letter guessing and full-word guessing
- Score tracking and leaderboard persistence
- SQLite database created automatically on first run
- Modern avatar selection
- Swagger API documentation in development

### Tech Stack

- Backend: ASP.NET Core 8
- ORM: Entity Framework Core
- Database: SQLite
- Frontend: HTML, JavaScript, Tailwind CSS

### Project Structure

- `Back-End/` contains the API, EF Core models, migrations, services, DTOs, and seed loader.
- `Front-End/` contains the browser UI and avatar assets.

### Getting Started

Run the backend:

```powershell
cd Back-End
dotnet restore
dotnet run --launch-profile http
```

The API runs at:

```text
http://localhost:7002
```

Run the frontend:

```powershell
cd Front-End
python -m http.server 5500
```

Then open:

```text
http://localhost:5500
```

### API Endpoints

- `GET /api/Game/health`
- `POST /api/Game/new`
- `POST /api/Game/{id}/guess`
- `POST /api/Game/{id}/guess-word`
- `GET /api/Game/{id}/state`
- `POST /api/Game/add-word`
- `POST /api/Game/score`
- `GET /api/Game/leaderboard`

### Security Notes

- No MySQL credentials are required.
- The project uses a local SQLite database file.
- Generated database files such as `wordguessgame.db`, `*.db-wal`, and `*.db-shm` are ignored by Git.
- Build outputs, IDE folders, local user files, and local environment override files are ignored.

## Türkçe

WordGuessGame, ASP.NET Core Web API, Entity Framework Core, SQLite ve hafif bir HTML/CSS/JavaScript arayüzü ile geliştirilmiş Türkçe kelime tahmin oyunudur.

Oyundaki kelimeler Türkçedir ve `Back-End/Data/word-seed.json` dosyasından veritabanına yüklenir. Kelimeler zorluk seviyesine göre ayrılır.

### Özellikler

- Türkçe kelime havuzu
- Zorluk seviyesine göre kelime seçimi
- Zorluğa göre otomatik can sistemi: kolay `3`, orta `5`, zor `7`
- Harf tahmini ve tam kelime tahmini
- Skor ve liderlik tablosu
- İlk çalıştırmada otomatik oluşan SQLite veritabanı
- Modern avatar seçimi
- Geliştirme ortamında Swagger API dokümantasyonu

### Kullanılan Teknolojiler

- Backend: ASP.NET Core 8
- ORM: Entity Framework Core
- Veritabanı: SQLite
- Frontend: HTML, JavaScript, Tailwind CSS

### Proje Yapısı

- `Back-End/` API, modeller, migration dosyaları, servisler, DTO dosyaları ve seed yükleyicisini içerir.
- `Front-End/` tarayıcı arayüzünü ve avatar görsellerini içerir.

### Çalıştırma

Backend:

```powershell
cd Back-End
dotnet restore
dotnet run --launch-profile http
```

API adresi:

```text
http://localhost:7002
```

Frontend:

```powershell
cd Front-End
python -m http.server 5500
```

Tarayıcıda aç:

```text
http://localhost:5500
```

### Güvenlik Notları

- Projede gerçek veritabanı kullanıcı adı veya şifresi yoktur.
- SQLite yerel dosya olarak kullanılır.
- `wordguessgame.db`, `*.db-wal` ve `*.db-shm` gibi üretilen veritabanı dosyaları GitHub'a yüklenmeyecek şekilde ignore edilir.
- `bin/`, `obj/`, `.vs/`, kullanıcı dosyaları ve yerel ortam dosyaları GitHub'a eklenmez.
