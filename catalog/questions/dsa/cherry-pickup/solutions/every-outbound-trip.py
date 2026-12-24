from itertools import combinations

NONE = -10**4  # no path reaches the cell: so low that no cherries can lift it to zero


def best_return(grid):
    # Most cherries on one right-or-down path from the top-left to the bottom-right, thorns blocked.
    # Below zero when every such path is blocked. best[c] is for the c-th cell of the row being filled, from 1.
    best = [NONE] * (len(grid) + 1)
    best[1] = 0
    for row in grid:
        for c, cell in enumerate(row, 1):
            best[c] = NONE if cell == -1 else max(best[c], best[c - 1]) + cell
    return best[-1]


def cherry_pickup(grid):
    n = len(grid)
    answer = 0
    for downs in combinations(range(2 * n - 2), n - 1):
        # After t moves the trip is in row r, the number of downs so far. The other moves went right.
        trip = [(r, t - r) for t in range(2 * n - 1) for r in [sum(d < t for d in downs)]]
        if any(grid[r][c] == -1 for r, c in trip):
            continue
        picked = sum(grid[r][c] for r, c in trip)
        after = [[0 if (r, c) in trip else grid[r][c] for c in range(n)] for r in range(n)]
        back = best_return(after)
        if back >= 0:
            total = picked + back
            answer = max(answer, total)
    return answer
