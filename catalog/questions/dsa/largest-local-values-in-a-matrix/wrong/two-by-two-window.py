def largest_local(grid: list[list[int]]) -> list[list[int]]:
    # Wrong: only checks a 2x2 window instead of 3x3
    n = len(grid)
    res = [[0] * (n - 2) for _ in range(n - 2)]
    for r in range(n - 2):
        for c in range(n - 2):
            res[r][c] = max(grid[r + dr][c + dc] for dr in range(2) for dc in range(2))
    return res
