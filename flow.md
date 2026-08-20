# Development Flow — Trader Simulator

Dokumen ini mendefinisikan urutan kerja development project. Aturan detail tetap mengikuti `agent.md`, `architecture.md`, `rules.md`, dan `skill.md`.

## 1. Prinsip Flow

1. Kerjakan satu sistem atau satu screen per task.
2. Bangun fondasi data dan gameplay sebelum presentation/UI.
3. Gunakan ScriptableObject untuk data dan event untuk komunikasi antar sistem.
4. Setiap perubahan Unity diverifikasi lewat compile dan Console sebelum task dianggap selesai.
5. Jangan menghapus asset, mengubah balancing, merombak scene, mengubah project settings, atau commit tanpa permintaan eksplisit.

## 2. Urutan Pembangunan MVP

### Fase 0 — Project Baseline

1. Pastikan Unity `2022.3.62f1` membuka project tanpa compile error.
2. Tentukan scene aktif MVP. Dokumentasi menggunakan `Main.unity`, sedangkan project awal dapat memakai `SampleScene.unity`; jangan mengganti atau merombak scene tanpa keputusan eksplisit.
3. Periksa folder `Assets/Data`, `Assets/Scripts`, `Assets/UI`, dan scene yang tersedia.
4. Catat error baseline sebelum membuat perubahan.

### Fase 1 — Core Data

1. Buat atau pastikan model `ItemData`, `LocationData`, dan `GameConfig` tersedia di `Assets/Scripts/Core/`.
2. Buat asset item di `Assets/Data/Items/`.
3. Buat asset lokasi di `Assets/Data/Locations/`.
4. Buat atau gunakan konfigurasi game di `Assets/Data/Config/`.
5. Jangan menaruh harga, kapasitas, modifier, atau nilai balancing yang dapat berubah langsung di sistem.

### Fase 2 — Event Channels

1. Siapkan event channel yang diperlukan di `Assets/Scripts/EventChannels/`.
2. Gunakan channel untuk perubahan hari, perubahan wallet, dan transaksi berhasil.
3. Pastikan setiap subscriber melakukan subscribe di `OnEnable()` dan unsubscribe di `OnDisable()`.

### Fase 3 — Gameplay Foundation

Implementasikan dan verifikasi sistem dalam urutan berikut:

1. `WalletSystem` — modal, tambah uang, pengeluaran, dan event perubahan gold.
2. `InventorySystem` — cargo, jumlah item, kapasitas, dan validasi ruang.
3. `TimeManager` — hari aktif, `AdvanceDay()`, dan event perubahan hari.
4. `EconomyManager` — perhitungan harga dan refresh saat hari berubah.
5. `MarketManager` — penyimpanan serta akses harga aktif per lokasi.
6. `TradeSystem` — validasi dan eksekusi buy/sell melalui wallet, inventory, market, dan event transaksi.
7. `TravelSystem` — validasi tujuan, perpindahan lokasi, konsumsi waktu, dan refresh market.
8. `SaveSystem` — serialisasi gold, inventory, lokasi, dan hari menggunakan JSON di `Application.persistentDataPath`.

Setiap sistem harus dapat dikompilasi dan diuji secara lokal sebelum sistem berikutnya bergantung padanya.

### Fase 4 — Scene Wiring

1. Buat atau gunakan GameObject service/system sesuai kebutuhan scene.
2. Attach component melalui Unity/MCP, bukan mengedit YAML scene secara manual jika operasi editor tersedia.
3. Assign referensi ScriptableObject, event channel, dan system melalui Inspector.
4. Pastikan Camera dan main Light tersedia pada scene baru.
5. Simpan scene hanya setelah hierarchy dan referensi diverifikasi.

### Fase 5 — UI Toolkit

Bangun tiap screen sebagai satu task dengan pola tiga file:

1. `MainHud` — gold, hari, lokasi, dan ringkasan cargo.
2. `MarketScreen` — daftar item, harga, jumlah, Buy, dan Sell.
3. `InventoryScreen` — isi cargo dan kapasitas.
4. `TravelScreen` — daftar tujuan, waktu tempuh, dan tombol travel.
5. `UIManager` — mengatur screen aktif.

Untuk setiap screen:

1. Buat folder `Assets/UI/<ScreenName>/` jika belum ada.
2. Buat UXML untuk struktur dan binding name/class.
3. Buat USS untuk seluruh styling visual.
4. Buat controller di `Assets/Scripts/UI/`.
5. Query elemen sekali, bind event, refresh state, lalu unsubscribe saat disable.
6. Pastikan setiap class USS yang dipakai UXML/controller benar-benar tersedia.

## 3. Flow Satu Task

### Plan

1. Tentukan satu behavior yang ingin dibuat atau diperbaiki.
2. Baca file pemilik behavior, dependency terdekat, dan test atau call site terkait.
3. Tentukan file yang akan dibuat/diubah.
4. Nyatakan asumsi balancing atau keputusan scene bila diperlukan.

### Implement

1. Ikuti folder, namespace, naming, dan API yang sudah ada.
2. Edit file existing secara parsial.
3. Tambahkan header ringkas pada setiap file kode/UXML/USS baru.
4. Pisahkan business logic dari UI controller.
5. Gunakan event channel atau event C# untuk perubahan state lintas sistem.

### Verify

1. Trigger refresh/compile Unity setelah perubahan script.
2. Baca Console dan perbaiki seluruh compile error yang relevan.
3. Jalankan test terdekat atau smoke test Play Mode bila tersedia.
4. Untuk UI, cek UXML, USS, binding, event callback, dan refresh state.
5. Untuk asset/scene, cek referensi Inspector dan object yang digunakan.
6. Jangan menyatakan `Status: OK` sebelum verifikasi benar-benar berhasil.

### Report

Laporkan setiap file dengan format berikut:

```text
[CREATE|EDIT|DELETE] <path/file>
> Fungsi : <1 baris>
> Depend : <dependency utama atau ->
> Unity  : <langkah manual di Editor atau ->
> Status : OK | ERROR: <pesan singkat>
```

Tambahkan maksimal 1–3 baris untuk breaking change, next step, atau error yang belum terselesaikan.

## 4. Flow Data Utama

### Buy

```text
MarketScreenController
	→ TradeSystem.Buy(item, quantity)
	→ MarketManager.GetPrice(item, location)
	→ WalletSystem.CanAfford(price)
	→ InventorySystem.HasSpace(quantity)
	→ WalletSystem.SpendGold(price)
	→ InventorySystem.Add(item, quantity)
	→ ItemTradedEventChannel
	→ HUD, Market, dan Inventory refresh
```

### Sell

```text
InventoryScreenController atau MarketScreenController
	→ TradeSystem.Sell(item, quantity)
	→ InventorySystem.HasItem(item, quantity)
	→ MarketManager.GetPrice(item, location)
	→ InventorySystem.Remove(item, quantity)
	→ WalletSystem.AddGold(price)
	→ ItemTradedEventChannel
	→ HUD, Market, dan Inventory refresh
```

### Travel

```text
TravelScreenController
	→ TravelSystem.Travel(destination)
	→ validasi destination dan waktu tempuh
	→ TimeManager.AdvanceDay(days)
	→ ubah lokasi aktif
	→ EconomyManager refresh melalui OnDayChanged
	→ MarketScreen dan HUD refresh
```

## 5. Definition of Done

Task baru selesai jika:

- scope task tetap satu sistem atau satu screen;
- kode berada di folder dan namespace yang benar;
- tidak ada hardcode balancing yang melanggar arsitektur;
- compile Unity berhasil tanpa error baru;
- referensi Inspector/UI binding sudah diperiksa;
- unsubscribe event sudah tersedia;
- laporan mengikuti format log `rules.md` §8.1;
- perubahan scene, asset, balancing, settings, dan Git tetap dalam batas izin user.

## 6. Urutan Release MVP

1. Baseline project dan scene.
2. Core data serta asset awal.
3. Wallet dan inventory.
4. Time, economy, dan market.
5. Trade buy/sell.
6. Travel.
7. Save/load.
8. Scene wiring.
9. Main HUD.
10. Market, inventory, dan travel screen.
11. Full compile dan smoke test Play Mode.
12. Review MVP sebelum masuk backlog v0.2.
