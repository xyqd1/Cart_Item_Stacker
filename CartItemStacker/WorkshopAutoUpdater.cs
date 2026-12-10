using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Threading;
using Il2Cpp;
using Il2CppSteamworks;
using MelonLoader;
using MelonLoader.Utils;

namespace CartItemStacker;

internal static class WorkshopAutoUpdater
{
	internal const ulong WorkshopItemId = 3775738163uL;

	internal const string UpdaterFileName = "CartItemStacker.Updater.dll";

	private const string ModAssemblyName = "CartItemStacker";

	private const string ModFileName = "CartItemStacker.dll";

	private const string LegacyUpdaterFileName = "CartItemStacker.Updater.exe";

	private const string UpdaterDependenciesFileName = "CartItemStacker.Updater.deps.json";

	private const string UpdaterRuntimeConfigFileName = "CartItemStacker.Updater.runtimeconfig.json";

	private const string UpdaterDirectoryName = "CartItemStackerUpdater";

	private const string SuccessMarkerFileName = "update.success";

	private const string StateFileName = "CartItemStackerWorkshop.state";

	private const string LogFileName = "CartItemStackerUpdater.log";

	private const uint WorkshopStateSubscribed = 1u;

	private const uint WorkshopStateInstalled = 4u;

	private const uint WorkshopStateNeedsUpdate = 8u;

	private const uint WorkshopStateDownloading = 16u;

	private const uint WorkshopStateDownloadPending = 32u;

	private const uint WorkshopStateNotReady = 56u;

	private static int _checkStarted;

	private static bool _updateScheduled;

	internal static void CheckAfterInitialization()
	{
		if (!ModSettings.AutoUpdateFromWorkshop)
		{
			return;
		}
		if (!SteamManager.Initialized)
		{
			ModSettings.Debug("Workshop auto-update is waiting for Steam initialization.");
		}
		else if (Interlocked.Exchange(ref _checkStarted, 1) == 0)
		{
			try
			{
				CheckAndSchedule();
			}
			catch (Exception ex)
			{
				Melon<Mod>.Logger.Warning("Workshop update check failed without affecting the running mod. " + ex.GetType().Name + ": " + ex.Message);
			}
		}
	}

	internal static void OnApplicationQuit()
	{
		if (_updateScheduled)
		{
			Melon<Mod>.Logger.Msg("Data Center is closing; the verified Workshop update will now be installed for the next launch.");
		}
	}

	internal static void CleanupAfterSuccessfulUpdate()
	{
		string text = Path.Combine(MelonEnvironment.UserDataDirectory, "CartItemStackerUpdater");
		string path = Path.Combine(text, "update.success");
		if (!File.Exists(path))
		{
			return;
		}
		try
		{
			DeleteIfPresent(Path.Combine(text, "CartItemStacker.Updater.dll"));
			DeleteIfPresent(Path.Combine(text, "CartItemStacker.Updater.deps.json"));
			DeleteIfPresent(Path.Combine(text, "CartItemStacker.Updater.runtimeconfig.json"));
			DeleteIfPresent(Path.Combine(text, "CartItemStacker.Updater.exe"));
			File.Delete(path);
			if (Directory.Exists(text) && !Directory.EnumerateFileSystemEntries(text).Any())
			{
				Directory.Delete(text);
			}
			Melon<Mod>.Logger.Msg("The automatic Workshop update completed successfully; temporary updater files were removed.");
		}
		catch (Exception ex)
		{
			Melon<Mod>.Logger.Warning("The Workshop update succeeded, but its temporary updater files could not yet be removed: " + ex.Message);
		}
	}

	private static void CheckAndSchedule()
	{
		PublishedFileId_t nPublishedFileID = new PublishedFileId_t(3775738163uL);
		uint itemState = SteamUGC.GetItemState(nPublishedFileID);
		if ((itemState & 1) == 0)
		{
			Melon<Mod>.Logger.Msg("Workshop auto-update check complete: Cart Item Stacker Workshop item 3775738163 is not subscribed.");
			return;
		}
		if ((itemState & 4) == 0 || (itemState & 0x38u) != 0)
		{
			Interlocked.Exchange(ref _checkStarted, 0);
			ModSettings.Debug("Workshop auto-update is waiting for Steam to finish installing the subscribed item.");
			return;
		}
		if (!SteamUGC.GetItemInstallInfo(nPublishedFileID, out var _, out var pchFolder, 4096u, out var punTimeStamp) || string.IsNullOrWhiteSpace(pchFolder))
		{
			Melon<Mod>.Logger.Msg("Workshop auto-update check complete: no subscribed Cart Item Stacker Workshop installation was found.");
			return;
		}
		string text = Path.Combine(pchFolder, "CartItemStacker.dll");
		if (!File.Exists(text))
		{
			ModSettings.Debug("Workshop item does not contain 'CartItemStacker.dll'.");
			return;
		}
		string text2 = Path.Combine(MelonEnvironment.ModsDirectory, "CartItemStacker.dll");
		if (!File.Exists(text2))
		{
			Melon<Mod>.Logger.Warning("Workshop update destination is missing: '" + text2 + "'.");
			return;
		}
		AssemblyName assemblyName = AssemblyName.GetAssemblyName(text2);
		AssemblyName assemblyName2 = AssemblyName.GetAssemblyName(text);
		if (!string.Equals(assemblyName2.Name, "CartItemStacker", StringComparison.Ordinal) || !string.Equals(assemblyName.Name, "CartItemStacker", StringComparison.Ordinal) || (object)assemblyName.Version == null || (object)assemblyName2.Version == null)
		{
			Melon<Mod>.Logger.Warning("Workshop update candidate failed its assembly identity check.");
			return;
		}
		string text3 = ComputeSha256(text2);
		string text4 = ComputeSha256(text);
		string text5 = Path.Combine(MelonEnvironment.UserDataDirectory, "CartItemStackerWorkshop.state");
		uint appliedTimestamp = ReadAppliedTimestamp(text5);
		if (string.Equals(text3, text4, StringComparison.OrdinalIgnoreCase))
		{
			WriteAppliedTimestamp(text5, punTimeStamp);
			LogUpToDate(assemblyName.Version, assemblyName2.Version);
			return;
		}
		if (!WorkshopUpdateRules.ShouldStageUpdate(assemblyName.Version, assemblyName2.Version, punTimeStamp, appliedTimestamp, text3, text4))
		{
			LogUpToDate(assemblyName.Version, assemblyName2.Version);
			return;
		}
		string text6 = ExtractEmbeddedUpdater();
		if (text6 == null)
		{
			Melon<Mod>.Logger.Warning("A newer Workshop DLL was found, but the embedded updater could not be prepared. Install this update manually.");
			return;
		}
		string logPath = Path.Combine(MelonEnvironment.UserDataDirectory, "CartItemStackerUpdater.log");
		string successMarkerPath = Path.Combine(Path.GetDirectoryName(text6) ?? string.Empty, "update.success");
		using Process process = StartUpdater(text6, text, text2, text4, assemblyName2.Version, punTimeStamp, text5, logPath, successMarkerPath);
		if (process == null)
		{
			Melon<Mod>.Logger.Warning("Could not start the Workshop updater process. Install the new Workshop DLL manually.");
			return;
		}
		_updateScheduled = true;
		Melon<Mod>.Logger.Msg($"Cart Item Stacker update {assemblyName2.Version} is " + "available and verified. Automatic installation will begin after Data Center closes and will be active on the next launch.");
	}

	private static void LogUpToDate(System.Version installedVersion, System.Version workshopVersion)
	{
		string text = ((installedVersion == workshopVersion) ? $"version {installedVersion}" : $"installed {installedVersion}; Workshop {workshopVersion}");
		Melon<Mod>.Logger.Msg("Cart Item Stacker is up to date (" + text + ").");
	}

	private static Process StartUpdater(string updaterPath, string sourcePath, string destinationPath, string expectedHash, System.Version expectedVersion, uint workshopTimestamp, string statePath, string logPath, string successMarkerPath)
	{
		ProcessStartInfo startInfo = new ProcessStartInfo
		{
			FileName = FindDotNetHost(),
			WorkingDirectory = (Path.GetDirectoryName(updaterPath) ?? string.Empty),
			UseShellExecute = false,
			CreateNoWindow = true,
			WindowStyle = ProcessWindowStyle.Hidden,
			ArgumentList = { updaterPath }
		};
		AddArgument(startInfo, "--pid", Environment.ProcessId.ToString(CultureInfo.InvariantCulture));
		AddArgument(startInfo, "--source", sourcePath);
		AddArgument(startInfo, "--destination", destinationPath);
		AddArgument(startInfo, "--sha256", expectedHash);
		AddArgument(startInfo, "--version", expectedVersion.ToString());
		AddArgument(startInfo, "--timestamp", workshopTimestamp.ToString(CultureInfo.InvariantCulture));
		AddArgument(startInfo, "--state", statePath);
		AddArgument(startInfo, "--log", logPath);
		AddArgument(startInfo, "--success-marker", successMarkerPath);
		return Process.Start(startInfo);
	}

	private static void AddArgument(ProcessStartInfo startInfo, string name, string value)
	{
		startInfo.ArgumentList.Add(name);
		startInfo.ArgumentList.Add(value);
	}

	private static string ExtractEmbeddedUpdater()
	{
		try
		{
			string text = Path.Combine(MelonEnvironment.UserDataDirectory, "CartItemStackerUpdater");
			Directory.CreateDirectory(text);
			string text2 = Path.Combine(text, "CartItemStacker.Updater.dll");
			ExtractEmbeddedFile("CartItemStacker.Updater.dll", text2);
			ExtractEmbeddedFile("CartItemStacker.Updater.deps.json", Path.Combine(text, "CartItemStacker.Updater.deps.json"));
			ExtractEmbeddedFile("CartItemStacker.Updater.runtimeconfig.json", Path.Combine(text, "CartItemStacker.Updater.runtimeconfig.json"));
			return text2;
		}
		catch (Exception ex)
		{
			Melon<Mod>.Logger.Warning("Could not extract the embedded updater: " + ex.Message);
			return null;
		}
	}

	private static void ExtractEmbeddedFile(string resourceName, string destinationPath)
	{
		using Stream stream = typeof(WorkshopAutoUpdater).Assembly.GetManifestResourceStream(resourceName) ?? throw new InvalidDataException("Embedded updater resource '" + resourceName + "' is missing.");
		string text = destinationPath + ".pending";
		using (FileStream destination = File.Create(text))
		{
			stream.CopyTo(destination);
		}
		string b = ComputeSha256(text);
		if (File.Exists(destinationPath) && string.Equals(ComputeSha256(destinationPath), b, StringComparison.OrdinalIgnoreCase))
		{
			File.Delete(text);
		}
		else
		{
			File.Move(text, destinationPath, overwrite: true);
		}
	}

	private static string FindDotNetHost()
	{
		string text = (OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet");
		string environmentVariable = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH");
		if (!string.IsNullOrWhiteSpace(environmentVariable) && File.Exists(environmentVariable))
		{
			return environmentVariable;
		}
		string[] array = new string[3] { "DOTNET_ROOT", "DOTNET_ROOT_X64", "DOTNET_ROOT_ARM64" };
		for (int i = 0; i < array.Length; i++)
		{
			string environmentVariable2 = Environment.GetEnvironmentVariable(array[i]);
			if (!string.IsNullOrWhiteSpace(environmentVariable2))
			{
				string text2 = Path.Combine(environmentVariable2, text);
				if (File.Exists(text2))
				{
					return text2;
				}
			}
		}
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(RuntimeEnvironment.GetRuntimeDirectory()).Parent?.Parent?.Parent;
			if (directoryInfo != null)
			{
				string text3 = Path.Combine(directoryInfo.FullName, text);
				if (File.Exists(text3))
				{
					return text3;
				}
			}
		}
		catch
		{
		}
		return text;
	}

	private static void DeleteIfPresent(string path)
	{
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		DeletePendingIfPresent(path);
	}

	private static void DeletePendingIfPresent(string path)
	{
		string path2 = path + ".pending";
		if (File.Exists(path2))
		{
			File.Delete(path2);
		}
	}

	private static string ComputeSha256(string path)
	{
		using FileStream inputStream = File.OpenRead(path);
		using SHA256 sHA = SHA256.Create();
		return Convert.ToHexString(sHA.ComputeHash(inputStream));
	}

	private static uint ReadAppliedTimestamp(string path)
	{
		try
		{
			uint result;
			return (File.Exists(path) && uint.TryParse(File.ReadAllText(path).Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out result)) ? result : 0u;
		}
		catch
		{
			return 0u;
		}
	}

	private static void WriteAppliedTimestamp(string path, uint timestamp)
	{
		try
		{
			File.WriteAllText(path, Math.Max(ReadAppliedTimestamp(path), timestamp).ToString(CultureInfo.InvariantCulture));
		}
		catch (Exception ex)
		{
			ModSettings.Debug("Could not record Workshop baseline: " + ex.Message);
		}
	}
}
