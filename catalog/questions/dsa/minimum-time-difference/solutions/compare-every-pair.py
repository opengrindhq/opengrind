def find_min_difference(time_points: list[str]) -> int:
    minutes = [int(t[:2]) * 60 + int(t[3:]) for t in time_points]
    best = 1440
    for i in range(len(minutes)):
        for j in range(i + 1, len(minutes)):
            direct = abs(minutes[i] - minutes[j])
            # The other way round the clock crosses midnight.
            around = 1440 - direct
            gap = min(direct, around)
            best = min(best, gap)
    return best
