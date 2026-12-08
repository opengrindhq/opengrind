def find_min_difference(time_points: list[str]) -> int:
    # Wrong on purpose: compares neighbours in sorted order and never the last time with the first, across midnight.
    minutes = sorted(int(t[:2]) * 60 + int(t[3:]) for t in time_points)
    return min(current - previous for previous, current in zip(minutes, minutes[1:]))
