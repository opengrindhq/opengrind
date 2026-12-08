def min_days(times: list[int], orders: int) -> int:
    # Wrong on purpose: needs more items than the order, so an exact hit is skipped.
    lo, hi = 1, min(times) * orders
    while lo < hi:
        mid = (lo + hi) // 2
        if sum(mid // t for t in times) > orders:
            hi = mid
        else:
            lo = mid + 1
    return lo
