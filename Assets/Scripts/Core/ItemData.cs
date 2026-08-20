// File   : ItemData.cs
// Fungsi : Data item trading yang dapat dibuat sebagai asset ScriptableObject
// Depend : UnityEngine

using UnityEngine;

namespace TraderSim.Core
{
	[CreateAssetMenu(fileName = "ItemData_NewItem", menuName = "TraderSim/Data/Item")]
	public class ItemData : ScriptableObject
	{
		[SerializeField] private string itemId;
		[SerializeField] private string displayName;
		[SerializeField] private int basePrice = 1;
		[SerializeField] private int cargoSize = 1;

		public string ItemId => itemId;
		public string DisplayName => displayName;
		public int BasePrice => basePrice;
		public int CargoSize => cargoSize;
	}
}
