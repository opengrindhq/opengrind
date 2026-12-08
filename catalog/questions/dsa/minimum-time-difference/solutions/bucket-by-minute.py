def find_min_difference(time_points: list[str]) -> int:
    seen = [False] * 1440
    for t in time_points:
        minute = int(t[:2]) * 60 + int(t[3:])
        # Two entries at the same minute give a gap of zero.
        if seen[minute]:
            return 0
        seen[minute] = True
    marked = [m for m in range(1440) if seen[m]]
    # The gap across midnight, from the last marked minute back to the first.
    best = marked[0] + 1440 - marked[-1]
    for previous, current in zip(marked, marked[1:]):
        best = min(best, current - previous)
    return best
