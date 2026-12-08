def minimum_time(time: list[int], total_trips: int) -> int:
    # The fastest bus alone reaches the target by this time, so the answer is no larger.
    lo, hi = 1, min(time) * total_trips
    while lo < hi:
        mid = (lo + hi) // 2
        if sum(mid // t for t in time) >= total_trips:
            hi = mid
        else:
            lo = mid + 1
    return lo
