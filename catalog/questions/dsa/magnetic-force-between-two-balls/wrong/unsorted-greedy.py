def max_distance(position: list[int], m: int) -> int:
    # wrong: the greedy check walks the baskets in the order they were given
    def fits(force: int) -> bool:
        count, last = 1, position[0]
        for spot in position[1:]:
            if spot - last >= force:
                count += 1
                last = spot
                if count == m:
                    return True
        return False

    lo, hi = 1, max(position) - min(position)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if fits(mid):
            lo = mid
        else:
            hi = mid - 1
    return lo
