using System;
using Il2Cpp;

namespace CartItemStacker;

internal static class NativeSaveLifecycle
{
	private static SaveSystem.OnLoadingData _loadingData;

	private static SaveSystem.OnLoadingDataLater _loadingDataLater;

	private static bool _initialized;

	private static bool _loadInProgress;

	internal static bool LoadInProgress => _loadInProgress;

	internal static void Initialize()
	{
		if (!_initialized)
		{
			_loadingData = (Action)OnLoadingData;
			_loadingDataLater = (Action)OnLoadingDataLater;
			SaveSystem.onLoadingData += _loadingData;
			SaveSystem.onLoadingDataLater += _loadingDataLater;
			_initialized = true;
		}
	}

	private static void OnLoadingData()
	{
		_loadInProgress = true;
		ModSettings.Debug("Native save loading started; suspended trolley reconstruction.");
		TrolleyTargetPatch.NativeLoadStarted();
	}

	private static void OnLoadingDataLater()
	{
		_loadInProgress = false;
		ModSettings.Debug("Native save loading completed; scheduling trolley reconstruction.");
		TrolleyTargetPatch.NativeLoadCompleted();
	}
}
