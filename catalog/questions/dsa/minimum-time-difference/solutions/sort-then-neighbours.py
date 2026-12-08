def find_min_difference(time_points: list[str]) -> int:
    minutes = sorted(int(t[:2]) * 60 + int(t[3:]) for t in time_points)
    # The gap across midnight, from the last time of the day back to the first.
    best = minutes[0] + 1440 - minutes[-1]
    for previous, current in zip(minutes, minutes[1:]):
        best = min(best, current - previous)
    return best
