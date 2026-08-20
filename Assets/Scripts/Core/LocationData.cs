// File   : LocationData.cs
// Fungsi : Data lokasi trading dan modifier harga lokal
// Depend : UnityEngine

using UnityEngine;

namespace TraderSim.Core
{
	[CreateAssetMenu(fileName = "LocationData_NewLocation", menuName = "TraderSim/Data/Location")]
	public class LocationData : ScriptableObject
	{
		[SerializeField] private string locationId;
		[SerializeField] private string displayName;
		[SerializeField] private float priceModifier = 1f;
		[SerializeField] private int travelDays = 1;

		public string LocationId => locationId;
		public string DisplayName => displayName;
		public float PriceModifier => priceModifier;
		public int TravelDays => travelDays;
	}
}
