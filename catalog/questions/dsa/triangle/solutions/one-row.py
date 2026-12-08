def minimum_total(triangle: list[list[int]]) -> int:
    best = list(triangle[-1])
    for r in range(len(triangle) - 2, -1, -1):
        for j in range(r + 1):
            best[j] = triangle[r][j] + min(best[j], best[j + 1])
    return best[0]
