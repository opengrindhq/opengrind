def winners(xs: list[int], ys: list[int]) -> list[str]:
    # win[x][y] is True when the player about to move from cell (x, y) can force a win.
    win = [[False] * 16 for _ in range(16)]
    for total in range(2, 31):
        for x in range(1, 16):
            y = total - x
            if not 1 <= y <= 15:
                continue
            win[x][y] = any(
                1 <= nx <= 15 and 1 <= ny <= 15 and not win[nx][ny]
                for nx, ny in ((x - 2, y + 1), (x - 2, y - 1), (x + 1, y - 2), (x - 1, y - 2))
            )
    return ["First" if win[x][y] else "Second" for x, y in zip(xs, ys)]
