// File   : SaveSystem.cs
// Fungsi : Serialisasi dan pemulihan state game menggunakan JSON
// Depend : WalletSystem, InventorySystem, MarketManager, TimeManager, GameConfig

using System;
using System.IO;
using TraderSim.Core;
using UnityEngine;

namespace TraderSim.Systems
{
	public class SaveSystem : MonoBehaviour
	{
		[SerializeField] private GameConfig gameConfig;
		[SerializeField] private WalletSystem walletSystem;
		[SerializeField] private InventorySystem inventorySystem;
		[SerializeField] private MarketManager marketManager;
		[SerializeField] private TimeManager timeManager;
		[SerializeField] private string fileName = "trader-save.json";

		private string SavePath => Path.Combine(Application.persistentDataPath, fileName);

		public bool SaveGame()
		{
			if (gameConfig == null || walletSystem == null || inventorySystem == null || marketManager == null || timeManager == null)
				return false;

			SaveData data = new SaveData
			{
				gold = walletSystem.CurrentGold,
				day = timeManager.CurrentDay,
				locationId = marketManager.CurrentLocation != null ? marketManager.CurrentLocation.LocationId : string.Empty
			};
			foreach (var entry in inventorySystem.Items)
			{
				data.inventory.Add(new InventoryEntry { itemId = entry.Key.ItemId, quantity = entry.Value });
			}

			File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
			return true;
		}

		public bool LoadGame()
		{
			if (!File.Exists(SavePath) || gameConfig == null)
				return false;

			try
			{
				SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
				if (data == null)
					return false;
				walletSystem.SetGold(data.gold);
				timeManager.SetDay(data.day);
				inventorySystem.Clear();
				foreach (InventoryEntry entry in data.inventory)
				{
					ItemData item = Array.Find(gameConfig.AvailableItems, candidate => candidate != null && candidate.ItemId == entry.itemId);
					if (item != null)
						inventorySystem.SetItemQuantity(item, entry.quantity);
				}
				LocationData location = Array.Find(gameConfig.AvailableLocations, candidate => candidate != null && candidate.LocationId == data.locationId);
				if (location != null)
					marketManager.SetCurrentLocation(location);
				return true;
			}
			catch (Exception exception)
			{
				Debug.LogError($"Failed to load save: {exception.Message}");
				return false;
			}
		}

		[Serializable]
		private class SaveData
		{
			public int gold;
			public int day;
			public string locationId;
			public System.Collections.Generic.List<InventoryEntry> inventory = new System.Collections.Generic.List<InventoryEntry>();
		}

		[Serializable]
		private class InventoryEntry
		{
			public string itemId;
			public int quantity;
		}
	}
}
