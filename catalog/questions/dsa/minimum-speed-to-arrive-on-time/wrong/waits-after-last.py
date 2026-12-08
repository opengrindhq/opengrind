def min_speed_on_time(dist: list[int], hour: float) -> int:
    hundredths = round(hour * 100)

    def on_time(speed: int) -> bool:
        # Wrong on purpose: rounds the last ride up to a whole hour too.
        whole_hours = sum(-(-d // speed) for d in dist)
        return 100 * whole_hours * speed <= hundredths * speed

    low, high = 1, 10**7
    if not on_time(high):
        return -1
    while low < high:
        mid = (low + high) // 2
        if on_time(mid):
            high = mid
        else:
            low = mid + 1
    return low
