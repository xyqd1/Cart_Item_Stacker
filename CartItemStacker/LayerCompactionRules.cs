namespace CartItemStacker;

internal static class LayerCompactionRules
{
	internal static bool IsFromHigherRow(int candidateOrdinal, int removedOrdinal, int itemsPerRow)
	{
		if (candidateOrdinal >= 0 && removedOrdinal >= 0 && itemsPerRow > 0)
		{
			return candidateOrdinal / itemsPerRow > removedOrdinal / itemsPerRow;
		}
		return false;
	}
}
