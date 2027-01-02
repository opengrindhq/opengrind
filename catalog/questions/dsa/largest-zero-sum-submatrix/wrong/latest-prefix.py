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
            for right in range(m):
                total += column_sums[right]
                added = right + 1
                last = last_seen.get(total, added)
                width = added - last  # 0 when the total is new
                best = max(best, height * width)
                last_seen[total] = added
    return best
