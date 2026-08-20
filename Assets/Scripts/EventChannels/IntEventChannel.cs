// File   : IntEventChannel.cs
// Fungsi : Event channel untuk perubahan nilai integer seperti hari atau gold
// Depend : UnityEngine

using System;
using UnityEngine;

namespace TraderSim.EventChannels
{
	[CreateAssetMenu(fileName = "IntEventChannel_NewEvent", menuName = "TraderSim/Events/Int Event")]
	public class IntEventChannel : ScriptableObject
	{
		public event Action<int> Raised;

		public void Raise(int value)
		{
			Raised?.Invoke(value);
		}
	}
}
