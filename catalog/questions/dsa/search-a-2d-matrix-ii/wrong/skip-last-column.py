def search_matrix(matrix, target):
    # Wrong on purpose: the search window stops one cell before the end of each row.
    for row in matrix:
        lo, hi = 0, len(row) - 2
        while lo <= hi:
            mid = (lo + hi) // 2
            if row[mid] == target:
                return True
            if row[mid] < target:
                lo = mid + 1
            else:
                hi = mid - 1
    return False
