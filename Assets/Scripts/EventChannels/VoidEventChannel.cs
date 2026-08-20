// File   : VoidEventChannel.cs
// Fungsi : Event channel tanpa payload untuk sinyal perubahan state
// Depend : UnityEngine

using System;
using UnityEngine;

namespace TraderSim.EventChannels
{
	[CreateAssetMenu(fileName = "VoidEventChannel_NewEvent", menuName = "TraderSim/Events/Void Event")]
	public class VoidEventChannel : ScriptableObject
	{
		public event Action Raised;

		public void Raise()
		{
			Raised?.Invoke();
		}
	}
}
