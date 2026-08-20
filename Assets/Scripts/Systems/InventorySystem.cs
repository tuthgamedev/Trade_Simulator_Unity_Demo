// File   : InventorySystem.cs
// Fungsi : Mengelola cargo, jumlah item, kapasitas, dan validasi ruang
// Depend : GameConfig, ItemData

using System.Collections.Generic;
using TraderSim.Core;
using UnityEngine;

namespace TraderSim.Systems
{
	public class InventorySystem : MonoBehaviour
	{
		[SerializeField] private GameConfig gameConfig;
		private readonly Dictionary<ItemData, int> _items = new Dictionary<ItemData, int>();
		private int _cargoUsed;

		public int CargoUsed => _cargoUsed;
		public int CargoCapacity => gameConfig != null ? gameConfig.CargoCapacity : 0;
		public IReadOnlyDictionary<ItemData, int> Items => _items;

		public bool HasSpace(ItemData item, int quantity)
		{
			return item != null && quantity > 0 && item.CargoSize > 0 &&
				quantity <= (CargoCapacity - _cargoUsed) / item.CargoSize;
		}

		public bool HasItem(ItemData item, int quantity)
		{
			return item != null && quantity > 0 && _items.TryGetValue(item, out int current) && current >= quantity;
		}

		public int GetQuantity(ItemData item)
		{
			return item != null && _items.TryGetValue(item, out int quantity) ? quantity : 0;
		}

		public bool AddItem(ItemData item, int quantity)
		{
			if (!HasSpace(item, quantity))
				return false;

			_items[item] = GetQuantity(item) + quantity;
			_cargoUsed += item.CargoSize * quantity;
			return true;
		}

		public bool RemoveItem(ItemData item, int quantity)
		{
			if (!HasItem(item, quantity))
				return false;

			int remaining = _items[item] - quantity;
			if (remaining == 0)
				_items.Remove(item);
			else
				_items[item] = remaining;
			_cargoUsed -= item.CargoSize * quantity;
			return true;
		}

		public void Clear()
		{
			_items.Clear();
			_cargoUsed = 0;
		}

		public bool SetItemQuantity(ItemData item, int quantity)
		{
			if (item == null || quantity < 0)
				return false;

			int previous = GetQuantity(item);
			int newCargo = _cargoUsed - previous * item.CargoSize + quantity * item.CargoSize;
			if (newCargo < 0 || newCargo > CargoCapacity)
				return false;

			if (quantity == 0)
				_items.Remove(item);
			else
				_items[item] = quantity;
			_cargoUsed = newCargo;
			return true;
		}
	}
}
