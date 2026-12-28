def largest_submatrix(matrix: list[list[int]]) -> int:
    rows, cols = len(matrix), len(matrix[0])
    heights = [0] * cols  # how many 1s stand in each column, straight up from the current row
    best = 0
    for r in range(rows):
        for c in range(cols):
            heights[c] = heights[c] + 1 if matrix[r][c] == 1 else 0
        tallest = sorted(heights, reverse=True)  # a copy, so each height stays with its column
        for width in range(1, cols + 1):
            height = tallest[width - 1]  # the shortest of the first `width` columns
            area = height * width
            best = max(best, area)
    return best
