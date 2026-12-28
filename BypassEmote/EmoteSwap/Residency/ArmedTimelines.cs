using System;
using System.Collections.Generic;
using System.Linq;

namespace BypassEmote.EmoteSwap;

internal sealed class ArmedTimelines
{
    private readonly object _gate = new();

    private readonly Dictionary<int, ArmedTimeline> _armed = [];

    private sealed record ArmedTimeline(DateTime ExpiresUtc, HashSet<nint> ServedOwners);

    public void Arm(IReadOnlyList<ushort> timelineIds, DateTime utcNow)
    {
        lock (_gate)
        {
            DropExpired(utcNow);

            foreach (var timelineId in timelineIds)
                _armed[timelineId] = new ArmedTimeline(utcNow + TimeSpan.FromMinutes(2), []);
        }
    }

    public bool TryTake(nint owner, int timelineId, DateTime utcNow)
    {
        if (owner == 0)
            return false;

        lock (_gate)
        {
            DropExpired(utcNow);

            return _armed.TryGetValue(timelineId, out var armed) && armed.ServedOwners.Add(owner);
        }
    }

    public void Clear()
    {
        lock (_gate)
            _armed.Clear();
    }

    private void DropExpired(DateTime utcNow)
    {
        if (_armed.Count == 0)
            return;

        foreach (var timelineId in _armed.Where(entry => entry.Value.ExpiresUtc <= utcNow).Select(entry => entry.Key).ToList())
            _armed.Remove(timelineId);
    }
}
