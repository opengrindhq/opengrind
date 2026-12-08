def winners(xs: list[int], ys: list[int]) -> list[str]:
    # Wrong on purpose: cells are filled column by column, so a move one column right reads a cell not yet known.
    win = [[False] * 16 for _ in range(16)]
    for x in range(1, 16):
        for y in range(1, 16):
            win[x][y] = any(
                1 <= nx <= 15 and 1 <= ny <= 15 and not win[nx][ny]
                for nx, ny in ((x - 2, y + 1), (x - 2, y - 1), (x + 1, y - 2), (x - 1, y - 2))
            )
    return ["First" if win[x][y] else "Second" for x, y in zip(xs, ys)]
