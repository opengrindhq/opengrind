def minimum_total(triangle: list[list[int]]) -> int:
    totals = [list(row) for row in triangle]
    for r in range(len(triangle) - 2, -1, -1):
        for j in range(r + 1):
            totals[r][j] += min(totals[r + 1][j], totals[r + 1][j + 1])
    return totals[0][0]
