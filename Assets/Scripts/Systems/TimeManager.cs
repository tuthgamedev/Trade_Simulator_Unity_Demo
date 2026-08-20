// File   : TimeManager.cs
// Fungsi : Mengelola hari aktif dan event perubahan hari
// Depend : GameConfig, IntEventChannel

using TraderSim.Core;
using TraderSim.EventChannels;
using UnityEngine;

namespace TraderSim.Systems
{
	public class TimeManager : MonoBehaviour
	{
		[SerializeField] private GameConfig gameConfig;
		[SerializeField] private IntEventChannel dayChangedChannel;
		private int _currentDay;

		public int CurrentDay => _currentDay;

		private void Awake()
		{
			_currentDay = gameConfig != null ? gameConfig.StartingDay : 1;
		}

		public bool AdvanceDay(int days = 1)
		{
			if (days <= 0 || _currentDay > int.MaxValue - days)
				return false;

			_currentDay += days;
			dayChangedChannel?.Raise(_currentDay);
			return true;
		}

		public void SetDay(int day)
		{
			_currentDay = Mathf.Max(1, day);
			dayChangedChannel?.Raise(_currentDay);
		}
	}
}
