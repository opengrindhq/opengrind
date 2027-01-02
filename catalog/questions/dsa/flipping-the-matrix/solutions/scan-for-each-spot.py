def max_top_left_sum(matrix: list[list[int]]) -> int:
    size = len(matrix)
    half = size // 2
    total = 0
    for i in range(half):
        for j in range(half):
            far_row = size - 1 - i
            far_col = size - 1 - j
            best = matrix[i][j]
            for row in range(size):
                for col in range(size):
                    row_fits = row == i or row == far_row
                    col_fits = col == j or col == far_col
                    if row_fits and col_fits:
                        best = max(best, matrix[row][col])
            total += best
    return total
