def largest_submatrix(matrix: list[list[int]]) -> int:
    n = len(matrix[0])
    # heights[j]: how many 1s stack up in column j, ending at the current row.
    heights = [0] * n
    best = 0
    for row in matrix:
        for j in range(n):
            heights[j] = heights[j] + 1 if row[j] == 1 else 0
        # Tallest first: the first `rank` columns all reach the height of the last one of them.
        for rank, h in enumerate(sorted(heights, reverse=True), 1):
            best = max(best, h * rank)
    return best
