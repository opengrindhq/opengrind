def grid_game(grid: list[list[int]]) -> int:
    n = len(grid[0])
    best = None
    for j in range(n):
        # The first robot turns down at column j; zero every cell it walks on.
        top = [0 if c <= j else grid[0][c] for c in range(n)]
        bottom = [0 if c >= j else grid[1][c] for c in range(n)]
        # Try every turning column for the second robot.
        second = max(sum(top[: k + 1]) + sum(bottom[k:]) for k in range(n))
        if best is None or second < best:
            best = second
    return best
