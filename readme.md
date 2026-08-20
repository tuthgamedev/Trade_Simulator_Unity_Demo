# Trader Simulator (Simple) — Unity 2022.3.62f1

Simulasi trading sederhana: pemain berpindah antar lokasi, membeli barang murah, menjualnya di lokasi lain dengan harga lebih tinggi, mengelola modal, kapasitas cargo, dan waktu.

Project ini didesain untuk **develop cepat** dengan bantuan **AI coding agent via MCP** (Model Context Protocol), sehingga sebagian besar implementasi (script C#, UXML, USS, ScriptableObject data) dikerjakan/di-assist oleh AI mengikuti aturan di `rules.md` dan `agent.md`.

## Tech Stack

- **Engine**: Unity 2022.3.62f1 LTS
- **UI**: UI Toolkit (UXML + USS + C# UIController)
- **Data**: ScriptableObject (data-driven, tanpa hardcode)
- **AI Dev Tooling**: MCP server (mis. Unity MCP) yang menghubungkan AI agent ke Unity Editor (create script, edit scene, run play mode test, baca console)
- **Arsitektur**: Event-driven, sistem terpisah per tanggung jawab (lihat `architecture.md`)

## Fitur MVP (v0.1)

1. **Market System** — beberapa lokasi (kota), tiap lokasi punya daftar barang + harga yang fluktuatif.
2. **Trade System** — Buy/Sell barang, validasi cargo capacity & uang.
3. **Inventory/Cargo** — kapasitas terbatas, tampil di UI.
4. **Travel System** — pindah lokasi memakan waktu (tick hari) dan bisa mempengaruhi harga.
5. **Wallet** — modal awal, histori transaksi ringkas.
6. **Time/Day Cycle** — harga refresh tiap sekian hari, event acak sederhana (opsional v0.2).
7. **Save/Load** — simpan progres (JSON sederhana).
8. **UI Toolkit Screens** — Main HUD, Market Screen, Inventory Screen, Travel/Map Screen.

## Fitur Lanjutan (Backlog, bukan MVP)

- Random event (bandit, pajak, boom harga)
- Upgrade cargo/kapal/kendaraan
- NPC trader saingan
- Reputasi per kota

## Struktur Dokumen

| File | Isi |
|---|---|
| `readme.md` | Ringkasan project ini |
| `architecture.md` | Arsitektur teknis, sistem, folder structure, alur data, UI Toolkit pattern |
| `agent.md` | Cara AI agent bekerja di project ini (workflow, batasan, cara pakai MCP) |
| `skill.md` | Daftar "skill" spesifik yang harus dikuasai AI agent untuk project ini |
| `rules.md` | Aturan koding, konvensi penamaan, aturan UI Toolkit, aturan Git |

## Catatan untuk AI Agent

AI agent yang mengerjakan project ini **wajib hemat token**: laporan progres pakai format log ringkas per file (bukan paragraf), dan setiap file kode baru punya header comment sebagai dokumentasi (dibaca langsung di Unity Editor, bukan dijelaskan ulang di chat). Detail lengkap: `rules.md` §8.

## Quick Start

1. Buka project dengan Unity **2022.3.62f1**.
2. Buka scene `Assets/Scenes/Main.unity`.
3. Semua data barang/lokasi ada di `Assets/Data/*.asset` (ScriptableObject).
4. UI ada di `Assets/UI/<ScreenName>/` (masing-masing berisi `.uxml`, `.uss`, `.cs`).
5. Jalankan Play Mode untuk test manual.

## Roadmap Singkat

- **v0.1** — MVP: buy/sell, travel, inventory, save/load
- **v0.2** — Random event & harga dinamis lebih kompleks
- **v0.3** — Upgrade system & polish UI