def find_min_difference(time_points: list[str]) -> int:
    minutes = sorted(int(t[:2]) * 60 + int(t[3:]) for t in time_points)
    # The gap across midnight, from the last time of the day back to the first.
    wrap = minutes[0] + 1440 - minutes[-1]
    best = wrap
    for i in range(1, len(minutes)):
        previous = minutes[i - 1]
        current = minutes[i]
        gap = current - previous
        best = min(best, gap)
    return best
