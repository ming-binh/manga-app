# MangaApp

Website doc truyen duoc xay dung bang `ASP.NET Core` va `React`, lay cam hung giao dien tu project mau `TuTruyen.zip`, nhung toan bo backend va luong du lieu duoc viet lai de su dung `MangaDex API`.

## Muc tieu

- Tach rieng backend va frontend nhung van co the deploy chung trong mot project ASP.NET Core.
- To chuc code theo `3-layer architecture`.
- Tuan thu nguyen tac `SOLID` o muc thiet ke service, abstraction va dependency injection.
- Chi su dung giao dien/layout tu project mau, khong mang logic JSP/Java cu sang project moi.

## Cong nghe su dung

- Backend: `ASP.NET Core`
- Frontend: `React + Vite + React Router`
- Data source: `MangaDex API`
- Build target hien tai: `.NET 10`

## Cau truc solution

```text
MangaApp
|-- MangaApp.API
|   |-- Controllers
|   |-- ClientApp
|   |   |-- src
|   |   |-- public
|   |-- wwwroot
|
|-- MangaApp.Core
|   |-- Abstractions
|   |-- Models
|   |-- Queries
|   |-- Services
|
|-- MangaApp.Infrastructure
|   |-- Clients
|   |-- Configuration
|
|-- MangaApp.slnx
|-- NuGet.Config
```

## Kien truc 3 lop

### 1. `MangaApp.API`

Day la lop presentation.

Nhiem vu:

- expose REST API cho frontend
- cau hinh middleware, CORS, static files, fallback route
- khong chua business logic

File quan trong:

- [Program.cs](MangaApp.API/Program.cs)
- [HomeController.cs](MangaApp.API/Controllers/HomeController.cs)
- [MangaController.cs](MangaApp.API/Controllers/MangaController.cs)
- [ChaptersController.cs](MangaApp.API/Controllers/ChaptersController.cs)

### 2. `MangaApp.Core`

Day la lop business/core logic.

Nhiem vu:

- khai bao model nghiep vu
- dinh nghia interface/abstraction
- chua service use-case
- khong phu thuoc infrastructure

Vi du:

- `IMangaDexGateway`
- `IHomeService`
- `IMangaCatalogService`
- `IReaderService`

### 3. `MangaApp.Infrastructure`

Day la lop ket noi ben ngoai.

Nhiem vu:

- goi HTTP den MangaDex
- map response ngoai vao model noi bo
- dang ky dependency injection

File quan trong:

- [MangaDexGateway.cs](MangaApp.Infrastructure/Clients/MangaDexGateway.cs)
- [DependencyInjection.cs](MangaApp.Infrastructure/DependencyInjection.cs)
- [MangaDexOptions.cs](MangaApp.Infrastructure/Configuration/MangaDexOptions.cs)

## Cach ap dung SOLID

### Single Responsibility Principle

- moi service chi phu trach mot use-case ro rang
- controller chi nhan request va tra response
- gateway chi phu trach giao tiep MangaDex

### Open/Closed Principle

- mo rong qua interface va DI
- co the thay `IMangaDexGateway` bang implementation khac ma khong can sua business layer

### Liskov Substitution Principle

- cac abstraction trong `Core` co the duoc thay bang mock/fake implementation de test

### Interface Segregation Principle

- tach service theo vai tro: home, catalog, reader
- frontend/consumer khong bi ep phu thuoc nhung method khong can dung

### Dependency Inversion Principle

- `API` va `Core` phu thuoc abstraction
- `Infrastructure` cung cap implementation cu the thong qua DI

## Frontend React

Frontend nam trong:

```text
MangaApp.API/ClientApp
```

Bao gom:

- trang chu
- trang tim kiem
- trang chi tiet manga
- trang reader

Sau khi build, file frontend duoc dua vao:

```text
MangaApp.API/wwwroot
```

De `ASP.NET Core` co the phuc vu frontend nhu mot web app thong nhat.

## Nguon du lieu MangaDex

Project nay goi du lieu public tu MangaDex qua backend.

Mot so use-case hien tai:

- lay the loai
- lay danh sach manga noi bat
- lay danh sach manga moi cap nhat
- tim kiem manga
- lay chi tiet manga
- lay page image cua chapter

Tai lieu tham khao:

- https://api.mangadex.org/docs/
- https://gitlab.com/mangadex-pub/mangadex-api-docs

## Yeu cau moi truong

- `.NET SDK 10.0` hoac moi hon
- `Node.js` + `npm`

Luu y:

- Project dang target `net10.0` de phu hop voi SDK dang co san trong moi truong hien tai.
- `NuGet.Config` dang clear package sources de ho tro build offline trong workspace nay.

## Cach chay project

### 1. Chay backend

Tai thu muc goc:

```powershell
dotnet run --project .\MangaApp.API\MangaApp.API.csproj
```

Mac dinh project se doc frontend da build trong `wwwroot`.

### 2. Chay frontend o che do dev

```powershell
cd .\MangaApp.API\ClientApp
npm.cmd install
npm.cmd run dev
```

Vite dev server mac dinh:

```text
http://localhost:5173
```

Backend API:

```text
https://localhost:7089
http://localhost:5058
```

### 3. Build frontend production

```powershell
cd .\MangaApp.API\ClientApp
npm.cmd run build
```

Ket qua se duoc xuat vao:

```text
MangaApp.API/wwwroot
```

### 4. Build toan bo solution

Neu build trong moi truong nay, nen dung:

```powershell
dotnet build .\MangaApp.API\MangaApp.API.csproj -m:1 -p:RestoreDisableParallel=true
```

Tham so `-m:1` duoc su dung de tranh mot so van de process/file lock trong sandbox.

## Cac endpoint hien tai

### `GET /api/home`

Tra ve du lieu cho trang chu:

- genres
- heroManga
- latestManga
- featuredManga

### `GET /api/manga`

Tim manga theo query string:

- `keyword`
- `genreId`
- `language`
- `page`
- `pageSize`

### `GET /api/manga/{mangaId}`

Lay chi tiet manga va danh sach chapter.

### `GET /api/chapters/{chapterId}`

Lay thong tin chapter va danh sach anh de doc.

## Giao dien duoc chuyen doi tu project mau

Project mau goc la Java/JSP app. Trong project hien tai:

- khong tai su dung backend cu
- khong copy servlet/JSP logic cu
- chi tham khao bo cuc, phong cach, hinh anh/banner de viet lai React UI

Asset hinh anh da duoc dua vao:

```text
MangaApp.API/ClientApp/public/assets/images
```

## Cac file quan trong nen doc dau tien

- [MangaApp.API/Program.cs](MangaApp.API/Program.cs)
- [MangaApp.Infrastructure/Clients/MangaDexGateway.cs](MangaApp.Infrastructure/Clients/MangaDexGateway.cs)
- [MangaApp.Core/Abstractions/IMangaDexGateway.cs](MangaApp.Core/Abstractions/IMangaDexGateway.cs)
- [MangaApp.API/ClientApp/src/App.jsx](MangaApp.API/ClientApp/src/App.jsx)
- [MangaApp.API/ClientApp/src/styles.css](MangaApp.API/ClientApp/src/styles.css)

## Huong phat trien tiep theo

- them database rieng de luu user, yeu thich, lich su doc
- them auth/jwt
- them caching cho request MangaDex
- them unit test va integration test
- them pagination/chapter navigation day du hon
- them admin dashboard noi bo neu can

## Ghi chu

Neu muon dua project len Git, hay giu lai:

- `NuGet.Config`
- `.gitignore`
- `README.md`

va bo qua:

- `bin/`
- `obj/`
- `node_modules/`
- `.vs/`
- file log tam
