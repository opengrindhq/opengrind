def count_unguarded(m, n, guards, walls):
    # Wrong on purpose: guards are only checked along their own row.
    grid = [[0] * n for _ in range(m)]
    for r, c in walls:
        grid[r][c] = 2
    for r, c in guards:
        grid[r][c] = 1
    for gr, gc in guards:
        for dc in (1, -1):
            c = gc + dc
            while 0 <= c < n and grid[gr][c] not in (1, 2):
                grid[gr][c] = 3
                c += dc
    return sum(row.count(0) for row in grid)
