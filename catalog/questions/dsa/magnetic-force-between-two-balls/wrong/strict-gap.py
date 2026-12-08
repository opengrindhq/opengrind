def max_distance(position: list[int], m: int) -> int:
    # wrong: a basket counts only when it is strictly farther than the gap
    spots = sorted(position)

    def fits(force: int) -> bool:
        count, last = 1, spots[0]
        for spot in spots[1:]:
            if spot - last > force:
                count += 1
                last = spot
                if count == m:
                    return True
        return False

    lo, hi = 1, spots[-1] - spots[0]
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if fits(mid):
            lo = mid
        else:
            hi = mid - 1
    return lo
