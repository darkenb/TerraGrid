using HarmonyLib;
using System;

namespace BUG_TerraGrid;

/// <summary>Native restore keeps touched tile indices in a buffer sized once, by the first caller's index array</summary>
/// <remarks>Area painting calls it with 100 slots; Galactic Scale's 20x20 brush then passes 400 and the game threw
/// IndexOutOfRangeException in ComputeRestoreTerrainReform. Grow the buffer to the caller's array instead.</remarks>
[HarmonyPatch]
internal static class RestoreBuffer
{
    [HarmonyPrefix, HarmonyPatch(typeof(PlanetFactory), nameof(PlanetFactory.ComputeRestoreTerrainReform))]
    private static void Grow(PlanetFactory __instance, int[] reformIndices) => Fit(ref __instance.tmp_reform_indices, reformIndices.Length);

    /// <summary>Grow <paramref name="buffer"/> to <paramref name="length"/>, keeping the indices native code clears next call</summary>
    internal static void Fit(ref int[] buffer, int length) { if (buffer != null && buffer.Length < length) Array.Resize(ref buffer, length); }
}
