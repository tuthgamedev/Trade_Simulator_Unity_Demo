// File   : TravelSystem.cs
// Fungsi : Memvalidasi perpindahan lokasi dan konsumsi hari
// Depend : GameConfig, TimeManager, MarketManager, LocationData

using TraderSim.Core;
using UnityEngine;

namespace TraderSim.Systems
{
	public class TravelSystem : MonoBehaviour
	{
		[SerializeField] private GameConfig gameConfig;
		[SerializeField] private TimeManager timeManager;
		[SerializeField] private MarketManager marketManager;

		public string LastFailureReason { get; private set; }

		public bool Travel(LocationData destination)
		{
			if (destination == null || destination == marketManager.CurrentLocation)
				return Fail("Invalid destination.");
			if (gameConfig == null || !System.Array.Exists(gameConfig.AvailableLocations, location => location == destination))
				return Fail("Destination is unavailable.");
			if (destination.TravelDays <= 0 || !timeManager.AdvanceDay(destination.TravelDays))
				return Fail("Travel time is invalid.");

			marketManager.SetCurrentLocation(destination);
			LastFailureReason = string.Empty;
			return true;
		}

		private bool Fail(string reason)
		{
			LastFailureReason = reason;
			return false;
		}
	}
}
