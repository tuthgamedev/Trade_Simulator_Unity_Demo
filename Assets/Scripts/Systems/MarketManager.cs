// File   : MarketManager.cs
// Fungsi : Menyimpan dan menyediakan harga aktif berdasarkan lokasi
// Depend : GameConfig, EconomyManager, LocationData, ItemData

using System.Collections.Generic;
using TraderSim.Core;
using UnityEngine;

namespace TraderSim.Systems
{
	public class MarketManager : MonoBehaviour
	{
		[SerializeField] private GameConfig gameConfig;
		[SerializeField] private EconomyManager economyManager;
		[SerializeField] private LocationData startingLocation;
		private readonly Dictionary<LocationData, Dictionary<ItemData, int>> _activePrices = new Dictionary<LocationData, Dictionary<ItemData, int>>();
		private LocationData _currentLocation;

		public LocationData CurrentLocation => _currentLocation;

		private void Awake()
		{
			_currentLocation = startingLocation != null ? startingLocation : gameConfig != null ? gameConfig.StartingLocation : null;
			RefreshAllMarkets();
		}

		private void OnEnable()
		{
			if (economyManager != null)
				economyManager.PricesRefreshed += RefreshAllMarkets;
		}

		private void OnDisable()
		{
			if (economyManager != null)
				economyManager.PricesRefreshed -= RefreshAllMarkets;
		}

		public int GetPrice(ItemData item, LocationData location = null)
		{
			LocationData target = location != null ? location : _currentLocation;
			return target != null && _activePrices.TryGetValue(target, out Dictionary<ItemData, int> prices) && prices.TryGetValue(item, out int price) ? price : 0;
		}

		public IReadOnlyDictionary<ItemData, int> GetActivePrices()
		{
			return _currentLocation != null && _activePrices.TryGetValue(_currentLocation, out Dictionary<ItemData, int> prices) ? prices : new Dictionary<ItemData, int>();
		}

		public bool SetCurrentLocation(LocationData location)
		{
			if (location == null || gameConfig == null || !System.Array.Exists(gameConfig.AvailableLocations, candidate => candidate == location))
				return false;

			_currentLocation = location;
			return true;
		}

		public void RefreshAllMarkets()
		{
			_activePrices.Clear();
			if (gameConfig == null || economyManager == null)
				return;

			foreach (LocationData location in gameConfig.AvailableLocations)
			{
				if (location == null)
					continue;
				_activePrices[location] = new Dictionary<ItemData, int>(economyManager.GetPrices(location));
			}
		}
	}
}
