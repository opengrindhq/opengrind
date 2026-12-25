def min_speed_on_time(dist: list[int], hour: float) -> int:
    # The hour has at most two decimals, so this is exact.
    hundredths = round(hour * 100)
    for speed in range(1, 10**7 + 1):
        # Every ride but the last is rounded up: the next one leaves at a whole hour.
        whole_hours = sum(-(-d // speed) for d in dist[:-1])
        # whole_hours + dist[-1] / speed <= hour, multiplied through so that nothing is rounded.
        if 100 * (whole_hours * speed + dist[-1]) <= hundredths * speed:
            return speed
    return -1
