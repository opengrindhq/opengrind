def largest_local(grid: list[list[int]]) -> list[list[int]]:
    n = len(grid)
    res = [[0] * (n - 2) for _ in range(n - 2)]
    for r in range(n - 2):
        for c in range(n - 2):
            mx = 0
            for dr in range(3):
                for dc in range(3):
                    val = grid[r + dr][c + dc]
                    if val > mx:
                        mx = val
            res[r][c] = mx
    return res
