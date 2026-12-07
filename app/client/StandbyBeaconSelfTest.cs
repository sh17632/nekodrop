// SPDX-License-Identifier: GPL-2.0-only
namespace NekoDrop;

/// <summary>--standby-beacon-selftest: what the engine is told about the standby beacon.</summary>
internal static class StandbyBeaconSelfTest
{
    public static int Run()
    {
        var fails = 0;
        void Check(bool ok, string what) { if (!ok) { fails++; Console.Error.WriteLine($"FAIL {what}"); } }

        Check(StandbyBeacon.Env(false) is null, "off: the engine is told nothing, so no beacon and no power cost");
        var on = StandbyBeacon.Env(true);
        Check(on == "60", $"on: the engine gets the pulse interval ({on ?? "null"})");
        Check(int.TryParse(on, System.Globalization.NumberStyles.Integer,
                           System.Globalization.CultureInfo.InvariantCulture, out var seconds) && seconds >= 15,
              "the interval is long enough that the advertisement stays on the air between pulses");
        Check(StandbyBeacon.Seconds.Equals(seconds),
              "the constant and the value handed to the engine agree, so the setting cannot drift from the patch");

        if (fails == 0) Console.WriteLine("standby beacon: ok");
        return fails;
    }
}
