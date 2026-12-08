def find_min_difference(time_points: list[str]) -> int:
    # Wrong on purpose: drops repeated times before comparing, so a repeat never shows up as a zero gap.
    minutes = sorted({int(t[:2]) * 60 + int(t[3:]) for t in time_points})
    best = minutes[0] + 1440 - minutes[-1]
    for previous, current in zip(minutes, minutes[1:]):
        best = min(best, current - previous)
    return best
