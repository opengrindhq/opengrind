def leftmost_column(matrix):
    rows, cols = matrix.dimensions()
    best = -1
    limit = cols  # a row only matters for columns below this
    for row in range(rows):
        lo, hi, found = 0, limit - 1, -1
        while lo <= hi:
            mid = (lo + hi) // 2
            if matrix.get(row, mid) == 1:
                found = mid
                hi = mid - 1
            else:
                lo = mid + 1
        if found != -1:
            best = found
            limit = found
    return best
