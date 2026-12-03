using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Godot;

public static class BeamNativeResolver
{
	private const string LibName = "beam_eye_tracker_client";
	private static bool _installed;

	public static void Install()
	{
		if (_installed)
			return;
		_installed = true;

		try
		{
			NativeLibrary.SetDllImportResolver(typeof(BeamNativeResolver).Assembly, Resolve);
		}
		catch (InvalidOperationException)
		{
			// A resolver was already registered for this assembly
		}
	}

	private static IntPtr Resolve(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
	{
		if (libraryName != LibName)
			return IntPtr.Zero; // let .NET handle everything else

		string[] candidates =
		{
			ProjectSettings.GlobalizePath("res://addons/beam_eye_tracker/bin/x86_64/beam_eye_tracker_client.dll"),
			Path.Combine(Path.GetDirectoryName(assembly.Location) ?? "", "beam_eye_tracker_client.dll"),
			Path.Combine(OS.GetExecutablePath().GetBaseDir(), "beam_eye_tracker_client.dll"),
		};

		foreach (var path in candidates)
		{
			if (File.Exists(path) && NativeLibrary.TryLoad(path, out IntPtr handle))
			{
				GD.Print($"Loaded Beam client DLL from: {path}");
				return handle;
			}
		}

		GD.PrintErr("Beam client DLL not found in any candidate path.");
		return IntPtr.Zero;
	}
}
