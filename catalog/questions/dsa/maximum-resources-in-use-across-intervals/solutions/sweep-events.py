def max_resources(starts: list[int], ends: list[int], counts: list[int]) -> int:
    events = []
    for s, e, c in zip(starts, ends, counts):
        events.append((s, 1, c))
        events.append((e, 0, -c))
    events.sort()  # by time; at a shared time an end (0) comes before a start (1)
    current = 0
    best = 0
    for time, kind, delta in events:
        current += delta
        best = max(best, current)
    return best
