def num_submatrix_sum_target(matrix: list[list[int]], target: int) -> int:
    rows, cols = len(matrix), len(matrix[0])
    # sums[r][c] is the total of every cell above row r and left of column c.
    sums = [[0] * (cols + 1) for _ in range(rows + 1)]
    for r in range(rows):
        for c in range(cols):
            sums[r + 1][c + 1] = matrix[r][c] + sums[r][c + 1] + sums[r + 1][c] - sums[r][c]
    count = 0
    for top in range(rows):
        for bottom in range(top, rows):
            for left in range(cols):
                for right in range(left, cols):
                    whole = sums[bottom + 1][right + 1]
                    above = sums[top][right + 1]
                    beside = sums[bottom + 1][left]
                    corner = sums[top][left]  # in both above and beside, so it goes back once
                    total = whole - above - beside + corner
                    if total == target:
                        count += 1
    return count
