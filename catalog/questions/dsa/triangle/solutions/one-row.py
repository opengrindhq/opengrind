def minimum_total(triangle: list[list[int]]) -> int:
    best = list(triangle[-1])  # the bottom row: each number is its own total
    for r in range(len(triangle) - 2, -1, -1):
        for j in range(r + 1):
            number = triangle[r][j]
            below = best[j]  # not yet written this pass: the total straight below
            right = best[j + 1]  # not yet written either: the total below and to the right
            smaller = min(below, right)
            best[j] = number + smaller
    return best[0]
