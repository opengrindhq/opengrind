def largest_local(grid: list[list[int]]) -> list[list[int]]:
    # Wrong: only checks the center and the 4 orthogonal neighbors (cross shape)
    n = len(grid)
    res = [[0] * (n - 2) for _ in range(n - 2)]
    cross_offsets = [(1, 1), (0, 1), (2, 1), (1, 0), (1, 2)]
    for r in range(n - 2):
        for c in range(n - 2):
            res[r][c] = max(grid[r + dr][c + dc] for dr, dc in cross_offsets)
    return res
