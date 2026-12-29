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
            now = power[i] + extra
            short = max(0, target - now)
            end = min(n, i + 2 * r + 1)  # the first city the new stations don't reach
            extra += short
            added[end] -= short
            used += short
            if used > k:
                return False
        return True

    lo, hi = min(power), min(power) + k
    while lo < hi:
        mid = (lo + hi + 1) // 2
        fits = enough(mid)
        if fits:
            lo = mid
        else:
            hi = mid - 1
    return lo
