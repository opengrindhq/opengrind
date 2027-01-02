def largest_zero_sum_submatrix(matrix: list[list[int]]) -> int:
    n, m = len(matrix), len(matrix[0])
    best = 0
    for top in range(n):
        column_sums = [0] * m
        for bottom in range(top, n):
            # column_sums[c] is the sum of column c from row top to row bottom.
            for c in range(m):
                column_sums[c] += matrix[bottom][c]
            height = bottom - top + 1
            for left in range(m):
                total = 0
                end = left - 1  # the last column of the widest zero-sum run from left; none yet
                for right in range(left, m):
                    total += column_sums[right]
                    if total == 0:
                        end = right
                width = end - left + 1  # 0 when no run was found
                area = height * width
                best = max(best, area)
    return best
