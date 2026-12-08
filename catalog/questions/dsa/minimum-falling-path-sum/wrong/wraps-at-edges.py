def min_falling_path_sum(matrix: list[list[int]]) -> int:
    # Wrong on purpose: the column index wraps around, so the left edge reads the right edge.
    n = len(matrix)
    best = list(matrix[0])
    for row in matrix[1:]:
        best = [row[j] + min(best[(j + d) % n] for d in (-1, 0, 1)) for j in range(n)]
    return min(best)
