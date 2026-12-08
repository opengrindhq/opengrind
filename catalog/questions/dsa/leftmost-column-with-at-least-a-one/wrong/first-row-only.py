def leftmost_column(matrix):
    # Binary searches the top row only, and never looks at the rows below it.
    rows, cols = matrix.dimensions()
    lo, hi, found = 0, cols - 1, -1
    while lo <= hi:
        mid = (lo + hi) // 2
        if matrix.get(0, mid) == 1:
            found = mid
            hi = mid - 1
        else:
            lo = mid + 1
    return found
