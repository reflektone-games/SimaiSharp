using System;
using System.Collections.Generic;
using SimaiSharp.Utilities;

namespace SimaiSharp.Commands;

public sealed class JumpCommand : Command
{
    private static readonly Dictionary<int, double> JumpMarkers = new();

    public JumpCommand()
    {
        JumpMarkers.Clear();
    }

    public override void Deserialize(ReadOnlySpan<byte> chartSpan)
    {
        var key = Hashing.ComputeHash(chartSpan);

        if (JumpMarkers.TryGetValue(key, out var time))
            SimaiDeserializer.SetTime(time);
        else
            JumpMarkers[key] = SimaiDeserializer.time;
    }
}
