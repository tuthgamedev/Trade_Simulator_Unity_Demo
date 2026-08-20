// File   : MainHudController.cs
// Fungsi : Menampilkan gold, hari, lokasi aktif, dan ringkasan cargo
// Depend : WalletSystem, InventorySystem, MarketManager, IntEventChannel, ItemTradedEventChannel

using TraderSim.EventChannels;
using TraderSim.Systems;
using UnityEngine;
using UnityEngine.UIElements;

namespace TraderSim.UI
{
	public class MainHudController : MonoBehaviour
	{
		[SerializeField] private UIDocument uiDocument;
		[SerializeField] private WalletSystem walletSystem;
		[SerializeField] private InventorySystem inventorySystem;
		[SerializeField] private MarketManager marketManager;
		[SerializeField] private IntEventChannel goldChangedChannel;
		[SerializeField] private IntEventChannel dayChangedChannel;
		[SerializeField] private ItemTradedEventChannel itemTradedChannel;

		private Label _goldLabel;
		private Label _dayLabel;
		private Label _locationLabel;
		private Label _cargoLabel;

		private void OnEnable()
		{
			BindElements();
			SubscribeEvents();
			Refresh();
		}

		private void OnDisable()
		{
			UnsubscribeEvents();
		}

		private void BindElements()
		{
			VisualElement root = uiDocument.rootVisualElement;
			_goldLabel = root.Q<Label>("gold-label");
			_dayLabel = root.Q<Label>("day-label");
			_locationLabel = root.Q<Label>("location-label");
			_cargoLabel = root.Q<Label>("cargo-label");
		}

		private void SubscribeEvents()
		{
			if (goldChangedChannel != null)
				goldChangedChannel.Raised += OnStateChanged;
			if (dayChangedChannel != null)
				dayChangedChannel.Raised += OnStateChanged;
			if (itemTradedChannel != null)
				itemTradedChannel.Raised += OnItemTraded;
		}

		private void UnsubscribeEvents()
		{
			if (goldChangedChannel != null)
				goldChangedChannel.Raised -= OnStateChanged;
			if (dayChangedChannel != null)
				dayChangedChannel.Raised -= OnStateChanged;
			if (itemTradedChannel != null)
				itemTradedChannel.Raised -= OnItemTraded;
		}

		private void OnStateChanged(int value)
		{
			Refresh();
		}

		private void OnItemTraded(TraderSim.Core.ItemData item, int quantity, bool isBuy)
		{
			Refresh();
		}

		private void Refresh()
		{
			if (_goldLabel != null)
				_goldLabel.text = $"Gold: {walletSystem?.CurrentGold ?? 0}";
			if (_dayLabel != null)
				_dayLabel.text = $"Day: {FindTimeManager()?.CurrentDay ?? 0}";
			if (_locationLabel != null)
				_locationLabel.text = $"Location: {marketManager?.CurrentLocation?.DisplayName ?? "-"}";
			if (_cargoLabel != null)
				_cargoLabel.text = $"Cargo: {inventorySystem?.CargoUsed ?? 0}/{inventorySystem?.CargoCapacity ?? 0}";
		}

		private TimeManager FindTimeManager()
		{
			return GetComponent<TimeManager>();
		}
	}
}
