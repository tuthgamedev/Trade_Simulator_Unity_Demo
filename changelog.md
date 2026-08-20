# Changelog

## 2026-08-20

### Fase 1 - Core Data

- [EDIT] `Assets/Scripts/Core/ItemData.cs` - Menambahkan model ScriptableObject item dengan ID, nama tampilan, harga dasar, dan ukuran cargo.
- [EDIT] `Assets/Scripts/Core/LocationData.cs` - Menambahkan model ScriptableObject lokasi dengan ID, nama tampilan, dan modifier harga.
- [EDIT] `Assets/Scripts/Core/GameConfig.cs` - Menambahkan konfigurasi modal awal, kapasitas cargo, hari awal, rentang noise ekonomi, daftar item, daftar lokasi, dan lokasi awal.
- [PENDING] Asset item, lokasi, dan konfigurasi di `Assets/Data/Items/`, `Assets/Data/Locations/`, dan `Assets/Data/Config/` belum dibuat.
- [PENDING] Verifikasi Console Unity setelah compile belum selesai.

### Fase 2 - Event Channels

- [EDIT] `Assets/Scripts/EventChannels/VoidEventChannel.cs` - Menambahkan channel ScriptableObject untuk event tanpa payload.
- [EDIT] `Assets/Scripts/EventChannels/IntEventChannel.cs` - Menambahkan channel ScriptableObject untuk event dengan payload integer.
- [EDIT] `Assets/Scripts/EventChannels/ItemTradedEventChannel.cs` - Menambahkan channel transaksi dengan payload item, jumlah, dan jenis buy/sell.
- [PENDING] Instance asset event channel dan wiring subscriber di scene belum dibuat.
- [OK] Validasi ketiga script event channel berhasil tanpa warning atau compile error.

### Fase 3 - Gameplay Foundation

- [EDIT] `Assets/Scripts/Systems/WalletSystem.cs` - Mengelola gold, validasi affordability, dan event perubahan gold.
- [EDIT] `Assets/Scripts/Systems/InventorySystem.cs` - Mengelola item cargo, jumlah, kapasitas, serta validasi ruang.
- [EDIT] `Assets/Scripts/Systems/TimeManager.cs` - Mengelola hari aktif, `AdvanceDay()`, dan event perubahan hari.
- [EDIT] `Assets/Scripts/Systems/EconomyManager.cs` - Menghasilkan harga per item/lokasi dan refresh saat hari berubah.
- [EDIT] `Assets/Scripts/Systems/MarketManager.cs` - Menyimpan serta menyediakan harga aktif per lokasi.
- [EDIT] `Assets/Scripts/Systems/TradeSystem.cs` - Memvalidasi dan mengeksekusi buy/sell melalui wallet, inventory, market, dan event transaksi.
- [EDIT] `Assets/Scripts/Systems/TravelSystem.cs` - Memvalidasi tujuan, mengonsumsi hari perjalanan, dan mengganti lokasi aktif.
- [EDIT] `Assets/Scripts/Systems/SaveSystem.cs` - Menyimpan dan memuat gold, inventory, lokasi, serta hari menggunakan JSON.
- [EDIT] `Assets/Scripts/Core/LocationData.cs` - Menambahkan durasi perjalanan per lokasi melalui field `TravelDays`.
- [OK] Refresh dan compile Unity selesai tanpa error Console; pemeriksaan workspace juga bersih.
- [PENDING] Asset `GameConfig`, item, lokasi, event channel, serta scene wiring belum dibuat atau diverifikasi.
