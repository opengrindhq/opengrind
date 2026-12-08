def max_resources(starts: list[int], ends: list[int], counts: list[int]) -> int:
    events = []
    for s, e, c in zip(starts, ends, counts):
        events.append((s, 1, c))
        events.append((e, 0, -c))
    events.sort()
    current = 0
    best = 0
    for _, _, delta in events:
        current += delta
        best = max(best, current)
    return best
