def min_paint_time(painters: int, boards: list[int], unit_time: int) -> int:
    # Wrong on purpose: finds the best cap but never applies the time per unit.
    def painters_needed(cap: int) -> int:
        count = 1
        load = 0
        for c in boards:
            if load + c > cap:
                count += 1
                load = c
            else:
                load += c
        return count

    lo, hi = max(boards), sum(boards)
    while lo < hi:
        mid = lo + (hi - lo) // 2
        if painters_needed(mid) <= painters:
            hi = mid
        else:
            lo = mid + 1
    return lo % 10000003
