def leftmost_column(matrix):
    rows, cols = matrix.dimensions()
    best = -1
    limit = cols  # only columns left of this one can still beat the best
    for row in range(rows):
        lo, hi, found = 0, limit - 1, -1
        while lo <= hi:
            mid = (lo + hi) // 2
            cell = matrix.get(row, mid)
            if cell == 1:
                found = mid
                hi = mid - 1
            else:
                lo = mid + 1
        if found != -1:
            best = found
            limit = found
    return best
