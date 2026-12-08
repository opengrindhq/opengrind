def winners(xs: list[int], ys: list[int]) -> list[str]:
    # Wrong on purpose: only the bottom and left edges are checked, so moves past row 15 or column 15 are allowed.
    win = [[False] * 20 for _ in range(20)]
    for total in range(2, 31):
        for x in range(1, 16):
            y = total - x
            if 1 <= y <= 15:
                win[x][y] = any(
                    nx >= 1 and ny >= 1 and not win[nx][ny]
                    for nx, ny in ((x - 2, y + 1), (x - 2, y - 1), (x + 1, y - 2), (x - 1, y - 2))
                )
    return ["First" if win[x][y] else "Second" for x, y in zip(xs, ys)]
