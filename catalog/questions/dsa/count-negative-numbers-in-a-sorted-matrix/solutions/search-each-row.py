def count_negatives(grid: list[list[int]]) -> int:
    cols = len(grid[0])
    total = 0
    for row in grid:
        lo, hi = 0, cols  # the row's negatives start somewhere from lo to hi
        while lo < hi:
            mid = (lo + hi) // 2
            value = row[mid]
            if value < 0:
                hi = mid
            else:
                lo = mid + 1
        count = cols - lo
        total += count
    return total
