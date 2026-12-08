def max_power(stations: list[int], r: int, k: int) -> int:
    n = len(stations)
    prefix = [0]
    for s in stations:
        prefix.append(prefix[-1] + s)
    power = [prefix[min(n, i + r + 1)] - prefix[max(0, i - r)] for i in range(n)]

    def enough(target: int) -> bool:
        # Walk left to right. A short city gets its missing stations as far right as their range
        # reaches, so they also help the cities after it.
        added = [0] * (n + 1)
        extra = used = 0
        for i in range(n):
            extra += added[i]
            short = target - power[i] - extra
            if short > 0:
                used += short
                if used > k:
                    return False
                extra += short
                added[min(n, i + 2 * r + 1)] -= short
        return True

    lo, hi = min(power), min(power) + k
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if enough(mid):
            lo = mid
        else:
            hi = mid - 1
    return lo
