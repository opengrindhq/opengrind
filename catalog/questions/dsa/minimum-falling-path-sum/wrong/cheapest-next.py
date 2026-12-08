def min_falling_path_sum(matrix: list[list[int]]) -> int:
    # Wrong on purpose: always steps to the cheapest cell in reach, without looking further down.
    n = len(matrix)
    col = min(range(n), key=lambda j: matrix[0][j])
    total = matrix[0][col]
    for i in range(1, n):
        options = [j for j in (col - 1, col, col + 1) if 0 <= j < n]
        col = min(options, key=lambda j: matrix[i][j])
        total += matrix[i][col]
    return total
