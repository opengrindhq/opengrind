def num_submatrix_sum_target(matrix: list[list[int]], target: int) -> int:
    rows, cols = len(matrix), len(matrix[0])
    # sums[r][c] is the total of the block above and to the left of cell (r, c), edges included.
    sums = [[0] * (cols + 1) for _ in range(rows + 1)]
    for r in range(rows):
        for c in range(cols):
            sums[r + 1][c + 1] = matrix[r][c] + sums[r][c + 1] + sums[r + 1][c] - sums[r][c]
    count = 0
    for r1 in range(rows):
        for r2 in range(r1 + 1, rows + 1):
            for c1 in range(cols):
                for c2 in range(c1 + 1, cols + 1):
                    total = sums[r2][c2] - sums[r1][c2] - sums[r2][c1] + sums[r1][c1]
                    if total == target:
                        count += 1
    return count
