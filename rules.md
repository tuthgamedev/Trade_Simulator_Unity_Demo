# Rules — Trader Simulator

Aturan wajib untuk siapa pun (manusia atau AI agent) yang menulis kode/asset di project ini.

## 1. Penamaan (Naming Convention)

- **Class, Method, Property**: `PascalCase` → `TradeSystem`, `GetPrice()`, `CurrentGold`.
- **Field private**: `camelCase` dengan prefix underscore → `_currentGold`, `_cargoCapacity`.
- **Field public/serialized**: `camelCase` tanpa underscore, gunakan `[SerializeField] private` + property publik jika perlu expose.
- **Konstanta**: `PascalCase` atau `UPPER_SNAKE_CASE` konsisten dipilih salah satu per file, jangan campur.
- **Asset ScriptableObject**: `<TipeData>_<NamaSpesifik>.asset` → `ItemData_Wheat.asset`, `LocationData_PortCity.asset`.
- **File UI Toolkit**: nama file UXML/USS/Controller harus identik dengan nama screen → `MarketScreen.uxml`, `MarketScreen.uss`, `MarketScreenController.cs`.
- **USS class**: `kebab-case` → `.item-row`, `.price-up`, `.btn-primary`.
- **Namespace**: `TraderSim.Core`, `TraderSim.Systems`, `TraderSim.UI`, `TraderSim.Data`.

## 2. Struktur Kode C#

- Satu file = satu class/interface publik.
- Method sebisa mungkin pendek (idealnya <30 baris); pecah jadi private method kecil kalau logic kompleks.
- Jangan taruh business logic di dalam UI Controller — controller hanya orkestrasi tampilan.
- Gunakan `event Action<T>` atau ScriptableObject event channel untuk komunikasi antar sistem, **hindari** referensi langsung antar Manager/Controller (`FindObjectOfType`, singleton berantai) kecuali untuk Manager inti yang memang dirancang sebagai service locator sederhana.
- Semua angka gameplay (harga dasar, kapasitas, modifier) **wajib** berasal dari ScriptableObject/`GameConfig`, tidak boleh magic number di kode.

## 3. Aturan Unity Umum

- Hindari logic berat di `Update()` — pakai event/callback kalau state hanya berubah saat ada aksi (misal harga hanya berubah saat hari berganti, bukan tiap frame).
- `Awake()` untuk setup referensi internal, `OnEnable()`/`OnDisable()` untuk subscribe/unsubscribe event — **selalu** unsubscribe untuk mencegah memory leak/duplicate call.
- Jangan `Destroy`/`Instantiate` berlebihan di runtime untuk list item UI kalau `ListView` (UI Toolkit) bisa dipakai dengan data binding.
- Target platform assumption: Desktop/Editor untuk development cepat (mobile-specific optimization belum jadi concern di MVP).

## 4. Aturan UI Toolkit (UXML / USS / C#)

- **1 screen = 1 folder = 3 file** (`.uxml`, `.uss`, controller `.cs`) — lihat `architecture.md` §4.
- UXML hanya berisi struktur elemen + `name`/class binding, **tidak** ada logic.
- USS untuk semua styling visual (warna, ukuran, spacing). Style dinamis (misal warna merah saat harga turun) boleh di-set dari C# via `AddToClassList`/`RemoveFromClassList`, bukan `style.color =` langsung, kecuali benar-benar diperlukan.
- Gunakan `GlobalStyle.uss` untuk variabel warna/spacing bersama (lewat USS custom property jika dipakai), supaya tema konsisten antar screen.
- Query elemen sekali di awal (`OnEnable`/cache reference), jangan `root.Q<T>()` berulang di setiap frame/update.

## 5. Data & Balancing

- Semua ItemData/LocationData baru harus lewat ScriptableObject asset, bukan hardcode di script atau di UXML.
- Perubahan nilai balancing besar (harga dasar, cargo cap default) harus disebutkan eksplisit ke user sebelum diterapkan, karena berdampak ke keseimbangan game.

## 6. Git & Commit (jika berlaku)

- Format commit: **Conventional Commits** → `feat: tambah trade system buy/sell`, `fix: perbaiki cargo capacity check`, `docs: update architecture.md`.
- Satu commit = satu perubahan logis (jangan gabung fitur UI + fix bug tidak berkaitan dalam satu commit).
- Jangan commit file `Library/`, `Temp/`, `.vs/`, `obj/` (pastikan sudah ada di `.gitignore` standar Unity).

## 7. Aturan Khusus untuk AI Agent

- Selalu ikuti `architecture.md` untuk lokasi file baru — jangan taruh script UI di `Systems/` atau sebaliknya.
- Jangan menghapus atau menimpa asset/file yang sudah ada tanpa konfirmasi user (lihat `agent.md` §3).
- Setelah membuat/mengubah script, wajib verifikasi compile berhasil (lihat `skill.md` → `mcp-unity-ops`) sebelum melaporkan task selesai.
- Kalau harus menyimpang dari rule di file ini karena permintaan eksplisit user, agent boleh mengikuti tapi tetap catat penyimpangan itu di ringkasan laporan ke user.

## 8. Efisiensi Token & Format Laporan (WAJIB — Sumber Aturan Utama)

Semua file lain (`agent.md`, `skill.md`) merujuk ke section ini. Jangan duplikat aturan ini di file lain — cukup link ke sini.

**Prinsip**: hemat token semaksimal mungkin, tapi detail teknis tetap lengkap untuk kebutuhan Unity Editor (lewat file itu sendiri, bukan lewat chat).

### 8.1 Format Log per File (dipakai setiap kali create/edit/delete file)

```
[CREATE|EDIT|DELETE] <path/file>
> Fungsi : <1 baris>
> Depend : <dependency utama atau "-">
> Unity  : <langkah manual di Editor jika ada, atau "-">
> Status : OK | ERROR: <pesan singkat>
```

Contoh:
```
[CREATE] Assets/Scripts/Systems/TradeSystem.cs
> Fungsi : Validasi & eksekusi buy/sell item
> Depend : WalletSystem, InventorySystem, ItemTradedEventChannel
> Unity  : attach ke GameObject "GameSystems" di scene Main
> Status : OK
```

Laporan ke user = kumpulan blok log ini + maksimal 1-3 baris catatan penting (breaking change/next step/error). **Tidak ada paragraf penjelasan tambahan** kecuali user eksplisit minta detail.

### 8.2 Header Comment Wajib di Setiap File Kode Baru

Header ini menggantikan penjelasan panjang di chat — dokumentasi menempel di file, terbaca langsung di Unity Editor/IDE.

C# (`.cs`):
```csharp
// File   : TradeSystem.cs
// Fungsi : Validasi & eksekusi buy/sell item antara wallet & inventory
// Depend : WalletSystem, InventorySystem, ItemTradedEventChannel
```

UXML — komentar baris pertama:
```xml
<!-- File: MarketScreen.uxml | Fungsi: Struktur UI Market Screen -->
```

USS — komentar baris pertama:
```css
/* File: MarketScreen.uss | Fungsi: Styling Market Screen */
```

### 8.3 Larangan Pemborosan Token

- Jangan tempel ulang seluruh isi file di chat — cukup format log §8.1. User buka file langsung di Unity Editor.
- Untuk edit kecil pada file yang sudah ada, pakai edit parsial (replace sebagian), jangan tulis ulang seluruh file kecuali file baru atau perubahan >50% isinya.
- Jangan mengulang penjelasan yang sudah ada di `readme.md`/`architecture.md` — cukup rujuk nama section-nya (mis. "lihat architecture.md §3 EconomyManager").
- Jangan pakai kalimat pembuka/penutup basa-basi ("Berikut adalah...", "Semoga membantu", dst).
- Jangan minta klarifikasi untuk hal yang asumsinya sudah jelas dari `readme.md`/`architecture.md` — langsung eksekusi dengan asumsi default project.
- Batch perubahan yang berkaitan jadi satu laporan, jangan lapor satu-satu per file kecil.