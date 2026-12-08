def minimum_total(triangle: list[list[int]]) -> int:
    # Wrong on purpose: every number takes the cheapest total in the row below, not one of the two that touch it.
    best = list(triangle[-1])
    for r in range(len(triangle) - 2, -1, -1):
        cheapest = min(best)
        best = [triangle[r][j] + cheapest for j in range(r + 1)]
    return best[0]
