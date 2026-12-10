using UnityEngine;

namespace CartItemStacker;

internal static class CartLocalGeometry
{
	internal static bool TryGetBounds(Transform cart, Component root, out Bounds bounds)
	{
		bounds = default(Bounds);
		if ((object)cart == null || (object)root?.transform == null)
		{
			return false;
		}
		bool flag = false;
		foreach (Renderer componentsInChild in root.GetComponentsInChildren<Renderer>(includeInactive: true))
		{
			if ((object)componentsInChild?.transform == null || !componentsInChild.enabled)
			{
				continue;
			}
			Bounds localBounds = componentsInChild.localBounds;
			for (int i = 0; i < 8; i++)
			{
				Vector3 position = localBounds.center + new Vector3(((i & 1) == 0) ? (0f - localBounds.extents.x) : localBounds.extents.x, ((i & 2) == 0) ? (0f - localBounds.extents.y) : localBounds.extents.y, ((i & 4) == 0) ? (0f - localBounds.extents.z) : localBounds.extents.z);
				Vector3 vector = cart.InverseTransformPoint(componentsInChild.transform.TransformPoint(position));
				if (!flag)
				{
					bounds = new Bounds(vector, Vector3.zero);
					flag = true;
				}
				else
				{
					bounds.Encapsulate(vector);
				}
			}
		}
		return flag;
	}

	internal static bool TryGetProjectedModelBounds(Component root, Quaternion cartLocalRotation, out Bounds bounds)
	{
		bounds = default(Bounds);
		if ((object)root?.transform == null)
		{
			return false;
		}
		bool flag = false;
		foreach (Renderer componentsInChild in root.GetComponentsInChildren<Renderer>(includeInactive: true))
		{
			if ((object)componentsInChild?.transform == null || !componentsInChild.enabled)
			{
				continue;
			}
			Bounds localBounds = componentsInChild.localBounds;
			for (int i = 0; i < 8; i++)
			{
				Vector3 position = localBounds.center + new Vector3(((i & 1) == 0) ? (0f - localBounds.extents.x) : localBounds.extents.x, ((i & 2) == 0) ? (0f - localBounds.extents.y) : localBounds.extents.y, ((i & 4) == 0) ? (0f - localBounds.extents.z) : localBounds.extents.z);
				Vector3 vector = root.transform.InverseTransformPoint(componentsInChild.transform.TransformPoint(position));
				Vector3 vector2 = cartLocalRotation * vector;
				if (!flag)
				{
					bounds = new Bounds(vector2, Vector3.zero);
					flag = true;
				}
				else
				{
					bounds.Encapsulate(vector2);
				}
			}
		}
		return flag;
	}

	internal static bool HasMeaningfulOverlap(Bounds cargo, Vector3 envelopeMin, Vector3 envelopeMax)
	{
		return LocalEnvelopeRules.HasMeaningfulOverlap(cargo.min.x, cargo.max.x, cargo.min.y, cargo.max.y, cargo.min.z, cargo.max.z, envelopeMin.x, envelopeMax.x, envelopeMin.y, envelopeMax.y, envelopeMin.z, envelopeMax.z);
	}
}
