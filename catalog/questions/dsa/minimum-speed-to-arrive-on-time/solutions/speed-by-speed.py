def min_speed_on_time(dist: list[int], hour: float) -> int:
    hundredths = round(hour * 100)
    for speed in range(1, 10**7 + 1):
        whole_hours = sum(-(-d // speed) for d in dist[:-1])
        if 100 * (whole_hours * speed + dist[-1]) <= hundredths * speed:
            return speed
    return -1
