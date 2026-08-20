// File   : EconomyManager.cs
// Fungsi : Menghasilkan harga item per lokasi dan refresh saat hari berubah
// Depend : GameConfig, TimeManager, IntEventChannel, VoidEventChannel

using System;
using System.Collections.Generic;
using TraderSim.Core;
using TraderSim.EventChannels;
using UnityEngine;

namespace TraderSim.Systems
{
	public class EconomyManager : MonoBehaviour
	{
		[SerializeField] private GameConfig gameConfig;
		[SerializeField] private IntEventChannel dayChangedChannel;
		[SerializeField] private VoidEventChannel pricesRefreshedChannel;
		private readonly Dictionary<LocationData, Dictionary<ItemData, int>> _prices = new Dictionary<LocationData, Dictionary<ItemData, int>>();

		public event Action PricesRefreshed;

		private void Awake()
		{
			RefreshAllPrices();
		}

		private void OnEnable()
		{
			if (dayChangedChannel != null)
				dayChangedChannel.Raised += OnDayChanged;
		}

		private void OnDisable()
		{
			if (dayChangedChannel != null)
				dayChangedChannel.Raised -= OnDayChanged;
		}

		public int GetPrice(ItemData item, LocationData location)
		{
			return item != null && location != null && _prices.TryGetValue(location, out Dictionary<ItemData, int> prices) && prices.TryGetValue(item, out int price)
				? price : 0;
		}

		public IReadOnlyDictionary<ItemData, int> GetPrices(LocationData location)
		{
			if (location != null && _prices.TryGetValue(location, out Dictionary<ItemData, int> prices))
				return prices;
			return new Dictionary<ItemData, int>();
		}

		public void RefreshAllPrices()
		{
			_prices.Clear();
			if (gameConfig == null)
				return;

			foreach (LocationData location in gameConfig.AvailableLocations)
			{
				if (location == null)
					continue;
				Dictionary<ItemData, int> prices = new Dictionary<ItemData, int>();
				foreach (ItemData item in gameConfig.AvailableItems)
				{
					if (item != null)
						prices[item] = CalculatePrice(item, location);
				}
				_prices[location] = prices;
			}
			pricesRefreshedChannel?.Raise();
			PricesRefreshed?.Invoke();
		}

		private int CalculatePrice(ItemData item, LocationData location)
		{
			float noise = UnityEngine.Random.Range(gameConfig.EconomyNoiseMinimum, gameConfig.EconomyNoiseMaximum);
			return Mathf.Max(1, Mathf.RoundToInt(item.BasePrice * location.PriceModifier * noise));
		}

		private void OnDayChanged(int day)
		{
			RefreshAllPrices();
		}
	}
}
