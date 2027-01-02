def max_top_left_sum(matrix: list[list[int]]) -> int:
    size = len(matrix)
    half = size // 2
    total = 0
    for i in range(half):
        for j in range(half):
            far_row = size - 1 - i
            far_col = size - 1 - j
            best = max(
                matrix[i][j],
                matrix[i][far_col],
                matrix[far_row][j],
                matrix[far_row][far_col],
            )
            total += best
    return total
