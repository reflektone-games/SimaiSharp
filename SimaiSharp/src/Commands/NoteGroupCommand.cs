using System;
using System.Collections.Generic;
using SimaiSharp.Utilities;

namespace SimaiSharp.Commands
{
    public sealed class NoteGroupCommand : Command
    {
        private static readonly Dictionary<int, int> NoteGroupAliases = new();

        public NoteGroupCommand() => NoteGroupAliases.Clear();

        public override void Deserialize(ReadOnlySpan<byte> chartSpan)
        {
            var key = Hashing.ComputeHash(chartSpan);

            if (NoteGroupAliases.TryGetValue(key, out var groupIndex))
                SimaiDeserializer.NextNoteGroup(groupIndex);
            else
            {
                NoteGroupAliases[key] = SimaiDeserializer.chart.noteGroups.Count;
                SimaiDeserializer.NextNoteGroup();
            }
        }
    }
}
