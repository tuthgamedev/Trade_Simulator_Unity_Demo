// File   : WalletSystem.cs
// Fungsi : Mengelola modal pemain dan event perubahan gold
// Depend : GameConfig, IntEventChannel

using TraderSim.Core;
using TraderSim.EventChannels;
using UnityEngine;

namespace TraderSim.Systems
{
	public class WalletSystem : MonoBehaviour
	{
		[SerializeField] private GameConfig gameConfig;
		[SerializeField] private IntEventChannel goldChangedChannel;
		private int _currentGold;

		public int CurrentGold => _currentGold;

		private void Awake()
		{
			_currentGold = gameConfig != null ? gameConfig.StartingGold : 0;
		}

		public bool CanAfford(int amount)
		{
			return amount >= 0 && _currentGold >= amount;
		}

		public void AddGold(int amount)
		{
			if (amount <= 0)
				return;

			_currentGold += amount;
			goldChangedChannel?.Raise(_currentGold);
		}

		public bool SpendGold(int amount)
		{
			if (amount <= 0 || !CanAfford(amount))
				return false;

			_currentGold -= amount;
			goldChangedChannel?.Raise(_currentGold);
			return true;
		}

		public void SetGold(int amount)
		{
			_currentGold = Mathf.Max(0, amount);
			goldChangedChannel?.Raise(_currentGold);
		}
	}
}
