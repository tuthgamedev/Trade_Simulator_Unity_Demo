# Architecture — Trader Simulator

## 1. Prinsip Desain

- **Data-driven**: semua barang, lokasi, harga dasar didefinisikan sebagai `ScriptableObject`, bukan hardcode di script.
- **Event-driven**: sistem tidak saling memanggil langsung sebisa mungkin, tapi lewat C# event atau event channel (ScriptableObject event) supaya loosely-coupled dan gampang di-extend AI agent tanpa merusak sistem lain.
- **Separation of concern**: Logic (Core) terpisah dari Presentation (UI Toolkit).
- **Cepat di-develop AI**: tiap sistem kecil, single-responsibility, mudah di-generate/di-edit satu-satu oleh AI agent lewat MCP tanpa perlu paham seluruh codebase sekaligus.

## 2. Folder Structure

```
Assets/
├── Data/                     # ScriptableObject assets (instance data)
│   ├── Items/                 # ItemData_*.asset
│   ├── Locations/             # LocationData_*.asset
│   └── Config/                # GameConfig.asset (starting gold, cargo cap, dsb)
├── Scripts/
│   ├── Core/                  # Definisi ScriptableObject class, model murni
│   │   ├── ItemData.cs
│   │   ├── LocationData.cs
│   │   └── GameConfig.cs
│   ├── Systems/                # Logic gameplay (non-UI)
│   │   ├── EconomyManager.cs
│   │   ├── MarketManager.cs
│   │   ├── TradeSystem.cs
│   │   ├── InventorySystem.cs
│   │   ├── WalletSystem.cs
│   │   ├── TimeManager.cs
│   │   ├── TravelSystem.cs
│   │   └── SaveSystem.cs
│   ├── EventChannels/          # ScriptableObject event channels
│   │   ├── VoidEventChannel.cs
│   │   ├── IntEventChannel.cs
│   │   └── ItemTradedEventChannel.cs
│   └── UI/                     # UIController per screen
│       ├── UIManager.cs
│       ├── MainHudController.cs
│       ├── MarketScreenController.cs
│       ├── InventoryScreenController.cs
│       └── TravelScreenController.cs
├── UI/                        # UI Toolkit assets
│   ├── Theme/
│   │   └── GlobalStyle.uss
│   ├── MainHud/
│   │   ├── MainHud.uxml
│   │   └── MainHud.uss
│   ├── MarketScreen/
│   │   ├── MarketScreen.uxml
│   │   └── MarketScreen.uss
│   ├── InventoryScreen/
│   │   ├── InventoryScreen.uxml
│   │   └── InventoryScreen.uss
│   └── TravelScreen/
│       ├── TravelScreen.uxml
│       └── TravelScreen.uss
└── Scenes/
    └── Main.unity
```

## 3. Core Systems

### EconomyManager
Menentukan fluktuasi harga per item per lokasi (mis. formula: `harga = hargaDasar * modifierLokasi * randomNoise`, di-refresh tiap `TimeManager` tick hari baru).

### MarketManager
Menyimpan state harga aktif per lokasi saat ini, expose method `GetPrice(ItemData, LocationData)`.

### TradeSystem
Validasi dan eksekusi transaksi:
- `Buy(ItemData, qty)` → cek `WalletSystem` cukup uang & `InventorySystem` cukup kapasitas.
- `Sell(ItemData, qty)` → cek stok di inventory.
- Setelah sukses, broadcast lewat `ItemTradedEventChannel` agar UI update otomatis.

### InventorySystem
Cargo list (Dictionary<ItemData, int>) + cargo capacity cek dari `GameConfig`.

### WalletSystem
Gold/cash saat ini, method `AddGold`, `SpendGold`, event `OnGoldChanged`.

### TimeManager
Day counter, method `AdvanceDay(int days)`, dipanggil oleh `TravelSystem` saat pindah lokasi. Broadcast `OnDayChanged` → dipakai `EconomyManager` untuk refresh harga.

### TravelSystem
Daftar lokasi & waktu tempuh antar lokasi, pindah lokasi = `TimeManager.AdvanceDay()` + ganti lokasi aktif + trigger refresh `MarketScreen`.

### SaveSystem
Serialize state penting (gold, inventory, lokasi, hari) ke JSON di `Application.persistentDataPath`.

## 4. UI Toolkit Pattern (UXML + USS + C#)

Aturan: **1 screen = 1 folder = 3 file** (`.uxml` struktur, `.uss` style, `.cs` controller).

Pola controller:
```csharp
public class MarketScreenController : MonoBehaviour
{
    [SerializeField] private UIDocument uiDocument;
    private VisualElement root;

    private void OnEnable()
    {
        root = uiDocument.rootVisualElement;
        BindElements();
        Refresh();
        // subscribe ke event channel, misal ItemTradedEventChannel
    }

    private void BindElements() { /* Query elements via root.Q<T>() */ }
    private void Refresh() { /* Populate list dari MarketManager */ }
    private void OnDisable() { /* unsubscribe event */ }
}
```

- Controller **tidak** menaruh business logic — hanya baca data dari Systems dan bind ke VisualElement.
- Semua styling lewat class USS (`.item-row`, `.price-up`, `.price-down`), hindari `style.xxx =` inline kecuali untuk nilai dinamis (misal warna berdasarkan naik/turun harga).
- `UIManager.cs` mengatur screen mana yang aktif (show/hide `UIDocument` atau root display).

## 5. Data Flow (contoh: Buy Item)

```
User klik tombol Buy di MarketScreen (UXML button)
    → MarketScreenController.OnBuyClicked()
    → TradeSystem.Buy(item, qty)
        → cek WalletSystem.CanAfford()
        → cek InventorySystem.HasSpace()
        → jika valid: WalletSystem.SpendGold(), InventorySystem.Add()
        → broadcast ItemTradedEventChannel
    → MainHudController & InventoryScreenController subscribe event → Refresh() otomatis
```

## 6. Integrasi MCP (AI-Assisted Dev)

MCP server (mis. Unity MCP) menghubungkan AI coding agent ke Unity Editor sehingga agent bisa:

- Membaca struktur project (assets, scripts, scene hierarchy)
- Membuat/mengedit script C#, `.uxml`, `.uss`
- Membuat ScriptableObject asset baru (ItemData/LocationData) via menu context
- Attach component ke GameObject di scene
- Trigger compile & baca error dari Console
- Menjalankan Play Mode test dasar (opsional)

AI agent **wajib** membaca `agent.md`, `skill.md`, `rules.md` sebelum melakukan perubahan apa pun ke project, agar konsisten dengan arsitektur ini.

Setiap operasi MCP (create script, buat asset, attach component) dilaporkan pakai **format log ringkas** (`rules.md` §8.1), bukan penjelasan panjang — detail teknis file cukup dibaca lewat header comment di file itu sendiri saat dibuka di Unity Editor.