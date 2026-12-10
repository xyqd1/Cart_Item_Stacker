using System;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

[RegisterTypeInIl2Cpp]
public sealed class TrolleyCollisionProbe : MonoBehaviour
{
	public TrolleyCollisionProbe(IntPtr pointer)
		: base(pointer)
	{
	}

	public void OnCollisionEnter(Collision collision)
	{
		TrolleyPhysicsDiagnostics.RecordCollision(base.gameObject, collision);
	}
}
