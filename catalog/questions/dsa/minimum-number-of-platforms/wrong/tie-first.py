def min_platforms(arrival: list[int], departure: list[int]) -> int:
    # Wrong on purpose: a departure sorts ahead of an arrival at the same time, so a platform is reused in that minute.
    events = [(t, 1) for t in arrival] + [(t, -1) for t in departure]
    events.sort()
    platforms = best = 0
    for time, change in events:
        platforms += change
        best = max(best, platforms)
    return best
