# Agent Guide — Trader Simulator

Dokumen ini adalah instruksi untuk AI coding agent (via MCP) yang mengerjakan/membantu development project ini. Tujuannya: development cepat, konsisten, aman (tidak merusak project yang sudah jalan), dan **hemat token**.

## 0. Prinsip Efisiensi Token (Baca Dulu)

Aturan lengkap ada di `rules.md` §8 — ini wajib diikuti di setiap task:

- Laporan ke user pakai **format log per file** (bukan paragraf) — lihat `rules.md` §8.1.
- Setiap file kode baru wajib punya **header comment ringkas** — lihat `rules.md` §8.2. Header ini menggantikan penjelasan panjang di chat karena bisa dibaca langsung di Unity Editor/IDE.
- Jangan tempel ulang isi file di chat, jangan basa-basi, jangan ulang penjelasan yang sudah ada di `readme.md`/`architecture.md` — cukup rujuk section-nya.
- Untuk perubahan kecil, edit parsial — jangan tulis ulang file penuh.

## 1. Urutan Baca Wajib Sebelum Mulai

Sebelum agent membuat/mengubah file apa pun, agent **harus** membaca urutan berikut:

1. `readme.md` — konteks project & fitur MVP
2. `architecture.md` — struktur folder, sistem, pola UI Toolkit
3. `rules.md` — konvensi koding & batasan
4. `skill.md` — skill spesifik yang relevan dengan task yang diminta

Jika salah satu file belum dibaca dalam sesi kerja saat ini, agent baca dulu sebelum edit kode.

## 2. Alur Kerja Agent (Plan → Implement → Verify → Report)

1. **Plan**
   - Pecah permintaan user jadi task kecil (per sistem/per screen).
   - Tentukan file apa saja yang akan dibuat/diubah, sebutkan ke user sebelum eksekusi jika perubahan besar (>3 file baru atau menyentuh sistem inti).
2. **Implement**
   - Buat/ubah file sesuai struktur folder di `architecture.md`.
   - Ikuti konvensi penamaan & style di `rules.md`.
   - Untuk data baru (item/lokasi), buat lewat ScriptableObject, jangan hardcode di script.
3. **Verify**
   - Lewat MCP: trigger compile Unity, baca Console untuk error/warning.
   - Jika ada error, perbaiki sebelum lapor selesai ke user.
   - Untuk perubahan UI, pastikan UXML mereferensikan USS class yang benar-benar ada di file USS terkait.
4. **Report**
   - Pakai **format log per file** dari `rules.md` §8.1 untuk tiap file yang dibuat/diubah/dihapus.
   - Tambahkan maksimal 1-3 baris catatan penting saja (breaking change, next step, error) — bukan paragraf.
   - Jangan klaim "sudah tested" kalau belum benar-benar verify lewat compile/play mode check (tulis `Status: OK` hanya jika sudah diverifikasi).

## 3. Cara Agent Memakai MCP (Unity Tooling)

Operasi yang boleh dilakukan agent lewat MCP:

- Membuat file C# baru di lokasi sesuai `architecture.md`
- Membuat/mengedit `.uxml` dan `.uss`
- Membuat ScriptableObject asset instance (misal `ItemData_Wheat.asset`)
- Attach/edit component pada GameObject di scene (mis. pasang `UIDocument`, assign field controller)
- Membaca Console untuk cek compile error
- Menjalankan Play Mode singkat untuk smoke test (opsional, jika tersedia)

Operasi yang **tidak boleh** dilakukan tanpa konfirmasi eksplisit dari user:

- Menghapus file/asset yang sudah ada
- Mengubah `GameConfig.asset` (nilai balancing) tanpa diminta
- Menimpa scene `Main.unity` secara besar-besaran (reorganisasi hierarchy total)
- Mengubah Unity project settings (Player Settings, Build Settings, package manifest)
- Push/commit ke Git tanpa diminta

## 4. Batasan Scope per Task

- Satu task = satu sistem atau satu screen. Jangan sekaligus mengubah banyak sistem tanpa diminta, supaya mudah di-review.
- Kalau task ambigu (misal "tambahkan fitur trading"), agent boleh membuat asumsi wajar dan menyatakan asumsi itu secara singkat, lalu lanjut implementasi — jangan berhenti hanya untuk bertanya jika sudah cukup konteks dari `readme.md`.

## 5. Komunikasi & Commit

- Gunakan bahasa yang sama dengan user (Indonesia) saat melaporkan progres.
- Format ringkasan commit (jika diminta membuat commit message): `<tipe>: <ringkasan singkat>` mengikuti Conventional Commits (lihat `rules.md` §6 Git).
- Semua laporan progres **wajib** pakai format log `rules.md` §8.1 — tidak ada bentuk lain (tidak ada tabel, tidak ada paragraf naratif).

## 6. Kapan Agent Harus Berhenti dan Bertanya

- Jika instruksi user bertentangan langsung dengan `architecture.md` (misal: minta hardcode harga di script, padahal harus ScriptableObject) — agent boleh menunjukkan konflik ini, tapi tetap ikuti instruksi user jika user menegaskan setelah diberi tahu.
- Jika task berpotensi menghapus data/asset penting — konfirmasi dulu.
- Jika error compile tidak bisa diperbaiki setelah beberapa percobaan — laporkan error lengkap ke user, jangan diam-diam skip.