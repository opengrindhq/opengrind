def min_speed_on_time(dist: list[int], hour: float) -> int:
    hundredths = round(hour * 100)
    # Wrong on purpose: the last ride may need a speed far above the longest ride.
    low, high = 1, max(dist)
    while low < high:
        mid = (low + high) // 2
        whole_hours = sum(-(-d // mid) for d in dist[:-1])
        if 100 * (whole_hours * mid + dist[-1]) <= hundredths * mid:
            high = mid
        else:
            low = mid + 1
    whole_hours = sum(-(-d // low) for d in dist[:-1])
    return low if 100 * (whole_hours * low + dist[-1]) <= hundredths * low else -1
