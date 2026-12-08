def min_time(hens: list[int], grains: list[int]) -> int:
    hens = sorted(hens)
    grains = sorted(grains)
    n = len(grains)

    def can_finish(t: int) -> bool:
        g = 0
        for h in hens:
            if g == n:
                return True
            x = grains[g]
            if x < h - t:
                return False
            if x >= h:
                if x - h > t:
                    continue
                reach = h + t
            else:
                d = h - x
                reach = h + max(t - 2 * d, (t - d) // 2)
            while g < n and grains[g] <= reach:
                g += 1
        return g == n

    # One hen alone can always eat everything within 2 * 10^9 seconds.
    lo, hi = 0, 2 * 10**9
    while lo < hi:
        mid = (lo + hi) // 2
        if can_finish(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
