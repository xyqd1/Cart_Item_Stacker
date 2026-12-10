namespace CartItemStacker;

internal static class CapacityRules
{
	internal static bool CanAddEquipmentHeight(int currentUnits, int additionalUnits, int configuredMaximumUnits)
	{
		if (currentUnits >= 0 && additionalUnits >= 0 && configuredMaximumUnits >= 0)
		{
			return (long)currentUnits + (long)additionalUnits <= configuredMaximumUnits;
		}
		return false;
	}

	internal static int ChooseLoadedEquipmentStack(int preferredStack, int size, int[] heights, int limit)
	{
		if (CanAddEquipmentHeight(heights[preferredStack], size, limit))
		{
			return preferredStack;
		}
		int num = 1 - preferredStack;
		if (!CanAddEquipmentHeight(heights[num], size, limit))
		{
			return -1;
		}
		return num;
	}

	internal static bool CanAddCableSpool(int currentSpools, int configuredMaximumSpools)
	{
		if (currentSpools >= 0 && configuredMaximumSpools > 0)
		{
			return currentSpools < configuredMaximumSpools;
		}
		return false;
	}

	internal static bool IsValidEquipmentLimit(int units)
	{
		if (units >= 24)
		{
			return units <= 42;
		}
		return false;
	}

	internal static bool IsValidCableSpoolLimit(int spools)
	{
		if (spools >= 1)
		{
			return spools <= 8;
		}
		return false;
	}
}
