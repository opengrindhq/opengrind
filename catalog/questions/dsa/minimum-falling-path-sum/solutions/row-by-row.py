def min_falling_path_sum(matrix: list[list[int]]) -> int:
    best = list(matrix[0])
    for row in matrix[1:]:
        # Each cell is reached from the cell above it or one step to either side.
        best = [value + min(best[max(j - 1, 0):j + 2]) for j, value in enumerate(row)]
    return min(best)
