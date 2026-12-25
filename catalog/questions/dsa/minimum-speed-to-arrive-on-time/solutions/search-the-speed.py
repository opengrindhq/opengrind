def min_speed_on_time(dist: list[int], hour: float) -> int:
    # The hour has at most two decimals, so this is exact.
    hundredths = round(hour * 100)

    def on_time(speed: int) -> bool:
        # Every ride but the last is rounded up: the next one leaves at a whole hour.
        whole_hours = sum(-(-d // speed) for d in dist[:-1])
        # whole_hours + last ride / speed <= hour, multiplied through so that nothing is rounded.
        return 100 * (whole_hours * speed + dist[-1]) <= hundredths * speed

    low, high = 1, 10**7
    if not on_time(high):
        return -1
    while low < high:
        mid = (low + high) // 2
        if on_time(mid):
            high = mid  # every faster speed is on time too; mid may still be the smallest
        else:
            low = mid + 1  # mid is late, so every slower speed is too
    return low
