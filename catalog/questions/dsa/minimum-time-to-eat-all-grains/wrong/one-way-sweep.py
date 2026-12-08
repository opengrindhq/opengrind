def min_time(hens: list[int], grains: list[int]) -> int:
    # Wrong on purpose: a hen covering grains to its left always goes left first, never right first.
    hens = sorted(hens)
    grains = sorted(grains)

    def can_finish(t: int) -> bool:
        g = 0
        for h in hens:
            if g == len(grains):
                break
            x = grains[g]
            if x < h - t:
                return False
            if x >= h:
                if x - h > t:
                    continue
                reach = h + t
            else:
                d = h - x
                reach = h + (t - 2 * d)
            while g < len(grains) and grains[g] <= reach:
                g += 1
        return g == len(grains)

    lo, hi = 0, 2 * 10**9
    while lo < hi:
        mid = (lo + hi) // 2
        if can_finish(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
