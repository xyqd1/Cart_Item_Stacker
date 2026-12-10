using System;

namespace CartItemStacker;

internal static class LocalEnvelopeRules
{
	internal static bool HasMeaningfulOverlap(float cargoMinX, float cargoMaxX, float cargoMinY, float cargoMaxY, float cargoMinZ, float cargoMaxZ, float envelopeMinX, float envelopeMaxX, float envelopeMinY, float envelopeMaxY, float envelopeMinZ, float envelopeMaxZ)
	{
		if (Fraction(cargoMinX, cargoMaxX, envelopeMinX, envelopeMaxX) >= 0.5f && Fraction(cargoMinZ, cargoMaxZ, envelopeMinZ, envelopeMaxZ) >= 0.5f)
		{
			return Fraction(cargoMinY, cargoMaxY, envelopeMinY, envelopeMaxY) >= 0.25f;
		}
		return false;
	}

	private static float Fraction(float minimum, float maximum, float rangeMinimum, float rangeMaximum)
	{
		float num = maximum - minimum;
		if (num <= 0.0001f)
		{
			if (!(minimum >= rangeMinimum) || !(minimum <= rangeMaximum))
			{
				return 0f;
			}
			return 1f;
		}
		return Math.Max(0f, Math.Min(maximum, rangeMaximum) - Math.Max(minimum, rangeMinimum)) / num;
	}
}
