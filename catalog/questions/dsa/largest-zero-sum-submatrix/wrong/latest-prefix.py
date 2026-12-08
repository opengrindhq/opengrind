def largest_zero_sum_submatrix(matrix: list[list[int]]) -> int:
    # Wrong on purpose: keeps the latest position of each running total instead of the first.
    n, m = len(matrix), len(matrix[0])
    best = 0
    for top in range(n):
        column_sums = [0] * m
        for bottom in range(top, n):
            for c in range(m):
                column_sums[c] += matrix[bottom][c]
            height = bottom - top + 1
            last_seen = {0: 0}
            total = 0
            for j in range(m):
                total += column_sums[j]
                if total in last_seen:
                    best = max(best, height * (j + 1 - last_seen[total]))
                last_seen[total] = j + 1
    return best
