def search_matrix(matrix, target):
    # Wrong on purpose: finds the first value not smaller than the target, but never checks it is equal.
    for row in matrix:
        lo, hi = 0, len(row)
        while lo < hi:
            mid = (lo + hi) // 2
            if row[mid] < target:
                lo = mid + 1
            else:
                hi = mid
        if lo < len(row):
            return True
    return False
