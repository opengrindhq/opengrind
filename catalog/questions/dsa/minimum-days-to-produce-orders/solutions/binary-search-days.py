def min_days(times: list[int], orders: int) -> int:
    lo, hi = 1, min(times) * orders
    while lo < hi:
        mid = (lo + hi) // 2
        made = 0
        for t in times:
            made += mid // t
            if made >= orders:
                break
        if made >= orders:
            hi = mid
        else:
            lo = mid + 1
    return lo
