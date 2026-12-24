def find_min_difference(time_points: list[str]) -> int:
    # One flag for each minute of the day, all 0 at first.
    seen = bytearray(1440)
    for t in time_points:
        minute = int(t[:2]) * 60 + int(t[3:])
        # Two entries at the same minute give a gap of zero.
        if seen[minute]:
            return 0
        seen[minute] = 1
    # Reading the flags from 0 to 1439 gives the times in order.
    marked = [m for m in range(1440) if seen[m]]
    # The gap across midnight, from the last marked minute back to the first.
    wrap = marked[0] + 1440 - marked[-1]
    best = wrap
    for i in range(1, len(marked)):
        gap = marked[i] - marked[i - 1]
        best = min(best, gap)
    return best
