namespace CartItemStacker;

internal static class SfpRoutingRules
{
	internal static bool IsBetterPartial(int candidateFill, int candidateSlot, int currentFill, int currentSlot)
	{
		if (candidateFill <= currentFill)
		{
			if (candidateFill == currentFill)
			{
				return candidateSlot < currentSlot;
			}
			return false;
		}
		return true;
	}
}
