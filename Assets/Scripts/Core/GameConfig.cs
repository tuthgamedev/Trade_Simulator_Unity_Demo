// File   : GameConfig.cs
// Fungsi : Konfigurasi awal dan parameter balancing global game
// Depend : ItemData, LocationData, UnityEngine

using UnityEngine;

namespace TraderSim.Core
{
	[CreateAssetMenu(fileName = "GameConfig", menuName = "TraderSim/Data/Game Config")]
	public class GameConfig : ScriptableObject
	{
		[SerializeField] private int startingGold = 1000;
		[SerializeField] private int cargoCapacity = 20;
		[SerializeField] private int startingDay = 1;
		[SerializeField] private float economyNoiseMinimum = 0.9f;
		[SerializeField] private float economyNoiseMaximum = 1.1f;
		[SerializeField] private ItemData[] availableItems;
		[SerializeField] private LocationData[] availableLocations;
		[SerializeField] private LocationData startingLocation;

		public int StartingGold => startingGold;
		public int CargoCapacity => cargoCapacity;
		public int StartingDay => startingDay;
		public float EconomyNoiseMinimum => economyNoiseMinimum;
		public float EconomyNoiseMaximum => economyNoiseMaximum;
		public ItemData[] AvailableItems => availableItems;
		public LocationData[] AvailableLocations => availableLocations;
		public LocationData StartingLocation => startingLocation;
	}
}
