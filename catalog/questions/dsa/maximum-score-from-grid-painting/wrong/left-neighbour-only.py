import itertools


def maximum_score(grid):
    # Wrong on purpose: a white cell scores only when the black cell is on its left.
    n = len(grid)
    best = 0
    for heights in itertools.product(range(n + 1), repeat=n):
        total = 0
        for r in range(n):
            for c in range(n):
                if r >= heights[c] and c > 0 and r < heights[c - 1]:
                    total += grid[r][c]
        best = max(best, total)
    return best
