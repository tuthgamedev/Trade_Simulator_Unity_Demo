// File   : TradeSystem.cs
// Fungsi : Validasi dan eksekusi transaksi buy/sell
// Depend : WalletSystem, InventorySystem, MarketManager, ItemTradedEventChannel

using TraderSim.Core;
using TraderSim.EventChannels;
using UnityEngine;

namespace TraderSim.Systems
{
	public class TradeSystem : MonoBehaviour
	{
		[SerializeField] private WalletSystem walletSystem;
		[SerializeField] private InventorySystem inventorySystem;
		[SerializeField] private MarketManager marketManager;
		[SerializeField] private ItemTradedEventChannel itemTradedChannel;

		public string LastFailureReason { get; private set; }

		public bool Buy(ItemData item, int quantity)
		{
			if (!ValidateQuantity(item, quantity) || !inventorySystem.HasSpace(item, quantity))
				return Fail("Insufficient cargo space.");

			int price = marketManager.GetPrice(item);
			if (!TryMultiply(price, quantity, out int total) || !walletSystem.CanAfford(total))
				return Fail("Insufficient gold.");
			if (!walletSystem.SpendGold(total) || !inventorySystem.AddItem(item, quantity))
				return Fail("Transaction could not be completed.");

			LastFailureReason = string.Empty;
			itemTradedChannel?.Raise(item, quantity, true);
			return true;
		}

		public bool Sell(ItemData item, int quantity)
		{
			if (!ValidateQuantity(item, quantity) || !inventorySystem.HasItem(item, quantity))
				return Fail("Insufficient item quantity.");

			int price = marketManager.GetPrice(item);
			if (!TryMultiply(price, quantity, out int total) || !inventorySystem.RemoveItem(item, quantity))
				return Fail("Transaction could not be completed.");

			walletSystem.AddGold(total);
			LastFailureReason = string.Empty;
			itemTradedChannel?.Raise(item, quantity, false);
			return true;
		}

		private static bool ValidateQuantity(ItemData item, int quantity)
		{
			return item != null && quantity > 0;
		}

		private static bool TryMultiply(int price, int quantity, out int total)
		{
			long result = (long)price * quantity;
			total = result > int.MaxValue ? 0 : (int)result;
			return price > 0 && total > 0;
		}

		private bool Fail(string reason)
		{
			LastFailureReason = reason;
			return false;
		}
	}
}
