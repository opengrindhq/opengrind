def max_selected_modules(capacities: list[int], thresholds: list[int]) -> int:
    events = [(e, 1) for e in thresholds] + [(s, -1) for s in capacities]
    # At the same value, an ending range (-1) sorts before a starting one (+1).
    events.sort()
    open_count = 0
    best = 0
    for _, delta in events:
        open_count += delta
        best = max(best, open_count)
    return best
