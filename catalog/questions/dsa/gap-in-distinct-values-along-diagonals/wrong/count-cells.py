def diagonal_gap(grid: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: counts the cells on each side of the diagonal instead of the distinct values.
    m, n = len(grid), len(grid[0])
    answer = [[0] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            up = min(r, c)
            down = min(m - 1 - r, n - 1 - c)
            answer[r][c] = abs(up - down)
    return answer
