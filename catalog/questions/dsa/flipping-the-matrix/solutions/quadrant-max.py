def max_top_left_sum(matrix: list[list[int]]) -> int:
    size = len(matrix)
    half = size // 2
    total = 0
    for i in range(half):
        for j in range(half):
            total += max(
                matrix[i][j],
                matrix[i][size - 1 - j],
                matrix[size - 1 - i][j],
                matrix[size - 1 - i][size - 1 - j],
            )
    return total
