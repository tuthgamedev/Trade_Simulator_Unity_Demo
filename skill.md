# Skills — Trader Simulator

Daftar "skill" yang harus dikuasai/diikuti AI agent saat mengerjakan project ini. Tiap skill berisi: kapan dipakai (trigger), dan langkah kerja standarnya.

## Aturan Umum Semua Skill (Token-Efficient Output)

Berlaku untuk SEMUA skill di bawah, tidak ditulis ulang per skill:

- Setiap file kode/UXML/USS baru **wajib** pakai header comment ringkas (`rules.md` §8.2).
- Langkah terakhir tiap skill selalu: **laporkan pakai format log** (`rules.md` §8.1) — bukan paragraf, bukan tempel ulang isi file.
- Edit file existing pakai partial replace, bukan tulis ulang penuh, kecuali perubahan mayor.

---

## Skill: `unity-uitoolkit-screen`

**Trigger**: Permintaan membuat/mengubah UI (screen, popup, HUD element).

**Langkah**:
1. Buat folder `Assets/UI/<NamaScreen>/` jika belum ada.
2. Buat `NamaScreen.uxml` — struktur elemen (VisualElement, Button, Label, ListView, dst), gunakan `name` attribute untuk elemen yang akan di-query dari C#.
3. Buat `NamaScreen.uss` — semua styling lewat class (`.title`, `.row`, `.btn-primary`), jangan pakai inline style di UXML kecuali darurat.
4. Buat `NamaScreenController.cs` di `Assets/Scripts/UI/` — query elemen via `root.Q<T>("name")`, bind event (`RegisterCallback<ClickEvent>`), subscribe ke event channel terkait.
5. Referensikan `GlobalStyle.uss` di UXML lewat `<Style src="..."/>` untuk konsistensi tema.
6. Pastikan controller unsubscribe semua event di `OnDisable()`.

---

## Skill: `scriptableobject-data`

**Trigger**: Permintaan menambah item baru, lokasi baru, atau data config baru.

**Langkah**:
1. Cek apakah class `ItemData`/`LocationData`/dsb sudah punya field yang dibutuhkan di `Assets/Scripts/Core/`. Tambah field jika perlu, jangan bikin class model baru yang duplikat.
2. Buat asset instance lewat `CreateAssetMenu` (mis. klik kanan → Create → TraderSim → Item), simpan di folder `Assets/Data/Items/` atau `Assets/Data/Locations/` sesuai jenisnya.
3. Isi nilai default yang masuk akal (harga dasar, kapasitas, dsb) — jangan biarkan nilai default 0 tanpa alasan.
4. Jangan hardcode angka gameplay di script; semua angka yang bisa berubah untuk balancing harus lewat ScriptableObject/`GameConfig`.

---

## Skill: `trade-system-logic`

**Trigger**: Permintaan terkait logic buy/sell/inventory/wallet.

**Langkah**:
1. Semua validasi (uang cukup, kapasitas cukup, stok cukup) dilakukan di layer `Systems/`, bukan di UI controller.
2. UI controller hanya memanggil method System dan menampilkan hasil (sukses/gagal + alasan).
3. Setiap transaksi sukses wajib broadcast lewat event channel (`ItemTradedEventChannel` atau serupa) supaya semua UI yang relevan auto-refresh, bukan saling reference manual antar controller.
4. Tulis logic dalam method kecil yang bisa dites terpisah (mis. `CanAfford()`, `HasCargoSpace()`) daripada satu method besar.

---

## Skill: `economy-balancing`

**Trigger**: Permintaan mengubah/menyusun formula harga, fluktuasi, atau event ekonomi.

**Langkah**:
1. Formula harga tetap sederhana dan mudah dibaca (hindari rumus matematis rumit di MVP).
2. Semua konstanta balancing (multiplier, range noise) taruh di `GameConfig.asset`, jangan hardcode magic number di `EconomyManager.cs`.
3. Refresh harga dipicu oleh event `OnDayChanged` dari `TimeManager`, bukan dipanggil manual dari tempat lain.
4. Sebelum mengubah formula existing, cek dampaknya ke gameplay (apakah masih mungkin profit trading) dan sebutkan asumsi balancing ke user.

---

## Skill: `mcp-unity-ops`

**Trigger**: Setiap kali agent perlu benar-benar menyentuh Unity Editor (bukan hanya menulis file teks) — membuat asset, attach component, compile check.

**Langkah**:
1. Gunakan MCP tool untuk operasi Editor-level (create asset, assign reference di Inspector, attach component) — jangan coba manipulasi file `.unity`/`.asset` secara manual sebagai teks kalau ada tool MCP yang lebih aman untuk itu.
2. Setelah membuat/mengubah script, trigger compile lewat MCP dan baca Console.
3. Jika ada error compile, perbaiki dan compile ulang sebelum melanjutkan task berikutnya.
4. Kalau MCP tool gagal/tidak tersedia untuk suatu operasi, laporkan ke user daripada berasumsi operasi berhasil.

---

## Skill: `save-load-json`

**Trigger**: Permintaan terkait fitur save/load progres.

**Langkah**:
1. Buat satu class `SaveData` (POCO, serializable) yang merepresentasikan seluruh state yang perlu disimpan (gold, inventory, lokasi aktif, hari).
2. Gunakan `JsonUtility` bawaan Unity untuk MVP (hindari dependency eksternal kecuali diminta).
3. Simpan di `Application.persistentDataPath`, jangan hardcode path absolut.
4. Sediakan fallback aman kalau file save tidak ditemukan (mulai game baru, bukan crash).