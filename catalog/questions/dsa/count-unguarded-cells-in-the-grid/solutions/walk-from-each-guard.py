def count_unguarded(m, n, guards, walls):
    # 0 empty, 1 guard, 2 wall, 3 empty cell seen by a guard
    grid = [[0] * n for _ in range(m)]
    for r, c in walls:
        grid[r][c] = 2
    for r, c in guards:
        grid[r][c] = 1
    for gr, gc in guards:
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            r, c = gr + dr, gc + dc
            while 0 <= r < m and 0 <= c < n and grid[r][c] not in (1, 2):
                grid[r][c] = 3
                r += dr
                c += dc
    return sum(row.count(0) for row in grid)
