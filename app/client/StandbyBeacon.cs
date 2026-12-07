// SPDX-License-Identifier: GPL-2.0-only
namespace NekoDrop;

/// <summary>
/// Keeps the AirDrop Bluetooth advertisement fresh while this PC is only
/// receiving, so an iPhone or Mac keeps listing it in its AirDrop panel.
///
/// Why a pulse and not just a running advertisement (measured 2026-12-07 on an
/// AX211 with an iPhone 14 Pro): the engine already keeps the beacon on while
/// receiving (#69, NEKODROP_BLE_STANDBY), but the publisher silently stops
/// going out over the air after a minute or two — its process and status stay
/// healthy — and the phone then drops the PC from the list. Reopening the share
/// sheet did not bring it back; one stop/start of the publisher did, at once.
/// The engine's beacon script restarts the publisher when its pulse file gets a
/// newer timestamp, so every <see cref="Seconds"/> seconds is one such pulse
/// (2.5 s off, fresh start). 60 s still held for a full five-minute test; 25 s
/// also worked.
/// </summary>
static class StandbyBeacon
{
    /// <summary>How often the engine restarts the advertisement, in seconds.</summary>
    public const int Seconds = 60;

    /// <summary>The value for the engine's environment, or null when the feature is off.</summary>
    public static string? Env(bool on) =>
        on ? Seconds.ToString(System.Globalization.CultureInfo.InvariantCulture) : null;
}
