def min_rooms(intervals: list[list[int]]) -> int:
    # Wrong on purpose: at the same moment, a start is counted before an end.
    events = []
    for s, e in intervals:
        events.append((s, 1))
        events.append((e, -1))
    events.sort(key=lambda ev: (ev[0], -ev[1]))
    busy = best = 0
    for time, delta in events:
        busy += delta
        best = max(best, busy)
    return best
