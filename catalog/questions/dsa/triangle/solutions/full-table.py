def minimum_total(triangle: list[list[int]]) -> int:
    # Each cell ends up holding the smallest total from its number down to the bottom row.
    totals = [list(row) for row in triangle]
    for r in range(len(triangle) - 2, -1, -1):
        for j in range(r + 1):
            number = triangle[r][j]
            below = totals[r + 1][j]
            right = totals[r + 1][j + 1]
            smaller = min(below, right)
            totals[r][j] = number + smaller
    return totals[0][0]
