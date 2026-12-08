def min_falling_path_sum(matrix: list[list[int]]) -> int:
    # Wrong on purpose: forgets the diagonal steps and only goes straight down.
    n = len(matrix)
    return min(sum(matrix[i][j] for i in range(n)) for j in range(n))
