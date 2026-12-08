def largest_local(grid: list[list[int]]) -> list[list[int]]:
    n = len(grid)
    res = [[0] * (n - 2) for _ in range(n - 2)]
    for r in range(n - 2):
        for c in range(n - 2):
            cells = [grid[r + dr][c + dc] for dr in range(3) for dc in range(3)]
            cells.sort()
            res[r][c] = cells[-1]
    return res
