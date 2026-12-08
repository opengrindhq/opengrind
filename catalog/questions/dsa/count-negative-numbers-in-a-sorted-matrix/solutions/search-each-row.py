def count_negatives(grid: list[list[int]]) -> int:
    total = 0
    for row in grid:
        lo, hi = 0, len(row)
        while lo < hi:
            mid = (lo + hi) // 2
            if row[mid] < 0:
                hi = mid
            else:
                lo = mid + 1
        total += len(row) - lo
    return total
