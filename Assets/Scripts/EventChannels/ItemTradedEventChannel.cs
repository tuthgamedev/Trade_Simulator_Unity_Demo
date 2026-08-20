// File   : ItemTradedEventChannel.cs
// Fungsi : Event channel untuk transaksi item yang berhasil
// Depend : ItemData, UnityEngine

using System;
using TraderSim.Core;
using UnityEngine;

namespace TraderSim.EventChannels
{
	[CreateAssetMenu(fileName = "ItemTradedEventChannel_NewEvent", menuName = "TraderSim/Events/Item Traded Event")]
	public class ItemTradedEventChannel : ScriptableObject
	{
		public event Action<ItemData, int, bool> Raised;

		public void Raise(ItemData item, int quantity, bool isBuy)
		{
			Raised?.Invoke(item, quantity, isBuy);
		}
	}
}
