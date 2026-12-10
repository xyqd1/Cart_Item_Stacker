using System;
using System.Collections.Generic;
using Il2Cpp;

namespace CartItemStacker;

internal static class ServerSectionCatalog
{
	private static readonly string[] SupportedRecordPrefixes = new string[5] { "ShopItemSO_Server_", "ShopItemSO_Switch_", "ShopItemSO_Router_", "ShopItemSO_Firewall_", "ShopItemSO_Rack47U" };

	private static readonly HashSet<string> Allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"ShopItemSO_Server_Blue1", "ShopItemSO_Server_Blue2", "ShopItemSO_Server_Green1", "ShopItemSO_Server_Green2", "ShopItemSO_Server_Purple1", "ShopItemSO_Server_Purple2", "ShopItemSO_Server_Yellow1", "ShopItemSO_Server_Yellow2", "ShopItemSO_Switch_16RJ", "ShopItemSO_Switch_32QSFP",
		"ShopItemSO_Switch_4QSFP_16SFP", "ShopItemSO_Switch_4SFP", "ShopItemSO_Router_4QSFP_16SFP 1", "ShopItemSO_Firewall_4QSFP_16SFP 2", "ShopItemSO_Rack47U", "ShopItemSO_Rack47U custom color"
	};

	internal static bool IsEquipment(UsableObject item)
	{
		if ((object)item != null && !ModuleTrayLayout.IsTray(item) && !ModuleTrayLayout.IsModule(item) && !PatchPanelLayerLayout.IsPatchPanel(item))
		{
			return !CableWheelLayout.IsCableWheel(item);
		}
		return false;
	}

	internal static bool IsKnown(UsableObject item, out string record)
	{
		record = item?.shopItemSO?.name ?? string.Empty;
		if (Allowed.Contains(record))
		{
			return true;
		}
		string[] supportedRecordPrefixes = SupportedRecordPrefixes;
		foreach (string value in supportedRecordPrefixes)
		{
			if (record.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return BoxLayerLayout.IsBox(item);
	}
}
