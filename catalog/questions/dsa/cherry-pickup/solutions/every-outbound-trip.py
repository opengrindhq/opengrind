from itertools import combinations


def best_return(grid):
    # Most cherries on one right-or-down path from the top-left to the bottom-right, thorns blocked.
    # None when every such path is blocked.
    n = len(grid)
    NONE = None
    best = [[NONE] * n for _ in range(n)]
    for r in range(n):
        for c in range(n):
            if grid[r][c] == -1:
                continue
            if r == 0 and c == 0:
                best[r][c] = grid[r][c]
                continue
            from_up = best[r - 1][c] if r > 0 else NONE
            from_left = best[r][c - 1] if c > 0 else NONE
            options = [v for v in (from_up, from_left) if v is not None]
            if options:
                best[r][c] = max(options) + grid[r][c]
    return best[n - 1][n - 1]


def cherry_pickup(grid):
    n = len(grid)
    answer = 0
    for downs in combinations(range(2 * n - 2), n - 1):
        down_moves = set(downs)
        r = c = 0
        trip = [(0, 0)]
        for t in range(2 * n - 2):
            if t in down_moves:
                r += 1
            else:
                c += 1
            trip.append((r, c))
        if any(grid[r][c] == -1 for r, c in trip):
            continue
        after = [row[:] for row in grid]
        picked = 0
        for r, c in trip:
            picked += after[r][c] == 1
            after[r][c] = 0
        back = best_return(after)
        if back is not None:
            answer = max(answer, picked + back)
    return answer
