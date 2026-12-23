def search_matrix(matrix, target):
    for row in matrix:
        lo, hi = 0, len(row) - 1
        while lo <= hi:
            mid = (lo + hi) // 2
            value = row[mid]
            if value == target:
                return True
            if value < target:
                lo = mid + 1
            else:
                hi = mid - 1
    return False
