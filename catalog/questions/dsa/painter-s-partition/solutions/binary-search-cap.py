def min_paint_time(painters: int, boards: list[int], unit_time: int) -> int:
    def painters_needed(cap: int) -> int:
        count, load = 1, 0
        for board in boards:
            if load + board > cap:
                count += 1
                load = board
            else:
                load += board
        return count

    total = sum(boards)
    lo, hi = max(boards), total
    while lo < hi:
        mid = lo + (hi - lo) // 2
        needed = painters_needed(mid)
        if needed <= painters:
            hi = mid  # mid works, so every larger cap does too; mid may still be the smallest
        else:
            lo = mid + 1  # mid needs too many painters, so every smaller cap does too
    return lo * unit_time % 10000003
