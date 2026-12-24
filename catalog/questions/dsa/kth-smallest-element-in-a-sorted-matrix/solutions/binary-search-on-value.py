def kth_smallest(matrix: list[list[int]], k: int) -> int:
    n = len(matrix)

    def count_at_most(x: int) -> int:
        total = 0
        c = n - 1  # never moves back right: the rows below hold no smaller cells
        for row in matrix:
            while c >= 0 and row[c] > x:
                c -= 1
            total += c + 1
        return total

    lo, hi = matrix[0][0], matrix[n - 1][n - 1]
    while lo < hi:
        mid = lo + (hi - lo) // 2
        count = count_at_most(mid)
        if count >= k:
            hi = mid  # mid may be the answer
        else:
            lo = mid + 1
    return lo
