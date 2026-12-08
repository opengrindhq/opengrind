def largest_submatrix(matrix: list[list[int]]) -> int:
    # Wrong on purpose: the tallest column is paired with every column that has any 1 in this row.
    n = len(matrix[0])
    heights = [0] * n
    best = 0
    for row in matrix:
        for j in range(n):
            heights[j] = heights[j] + 1 if row[j] == 1 else 0
        usable = sum(1 for h in heights if h > 0)
        best = max(best, max(heights) * usable)
    return best
