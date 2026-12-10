using System;

namespace CartItemStacker;

internal static class WorkshopUpdateRules
{
	internal static bool ShouldStageUpdate(Version currentVersion, Version candidateVersion, uint candidateTimestamp, uint appliedTimestamp, string currentHash, string candidateHash)
	{
		if ((object)currentVersion == null || (object)candidateVersion == null)
		{
			return false;
		}
		if (!IsSha256(currentHash) || !IsSha256(candidateHash))
		{
			return false;
		}
		if (string.Equals(currentHash, candidateHash, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		int num = candidateVersion.CompareTo(currentVersion);
		if (num < 0)
		{
			return false;
		}
		if (num > 0)
		{
			return true;
		}
		return candidateTimestamp > appliedTimestamp;
	}

	internal static bool IsSha256(string value)
	{
		if (value == null || value.Length != 64)
		{
			return false;
		}
		foreach (char c in value)
		{
			if ((c < '0' || c > '9') && (c < 'a' || c > 'f') && (c < 'A' || c > 'F'))
			{
				return false;
			}
		}
		return true;
	}
}
