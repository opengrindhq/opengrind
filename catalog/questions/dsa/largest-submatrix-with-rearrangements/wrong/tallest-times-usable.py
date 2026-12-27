def largest_submatrix(matrix: list[list[int]]) -> int:
    # Wrong on purpose: the tallest column is paired with every column that has any 1 in this row.
    rows, cols = len(matrix), len(matrix[0])
    heights = [0] * cols
    best = 0
    for r in range(rows):
        for c in range(cols):
            heights[c] = heights[c] + 1 if matrix[r][c] == 1 else 0
        tallest = max(heights)
        usable = sum(1 for height in heights if height > 0)
        claimed = tallest * usable
        best = max(best, claimed)
    return best
