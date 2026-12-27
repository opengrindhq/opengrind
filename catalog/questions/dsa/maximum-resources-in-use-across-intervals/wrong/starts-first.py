def max_resources(starts: list[int], ends: list[int], counts: list[int]) -> int:
    # Wrong on purpose: at a shared moment, the interval that starts is counted before the one that stops.
    events = []
    for s, e, c in zip(starts, ends, counts):
        events.append((s, 0, c))
        events.append((e, 1, -c))
    events.sort()
    current = 0
    best = 0
    for time, kind, delta in events:
        current += delta
        best = max(best, current)
    return best
