def largest_zero_sum_submatrix(matrix: list[list[int]]) -> int:
    n, m = len(matrix), len(matrix[0])
    best = 0
    for top in range(n):
        column_sums = [0] * m
        for bottom in range(top, n):
            for c in range(m):
                column_sums[c] += matrix[bottom][c]
            height = bottom - top + 1
            # Running total -> how many columns were added when it first came up.
            first_seen = {0: 0}
            total = 0
            for right in range(m):
                total += column_sums[right]
                added = right + 1
                if total not in first_seen:
                    first_seen[total] = added
                first = first_seen[total]
                width = added - first  # 0 when the total is new
                area = height * width
                best = max(best, area)
    return best
