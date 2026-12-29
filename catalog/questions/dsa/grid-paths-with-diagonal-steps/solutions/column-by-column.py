def count_paths(w: int, h: int, a: int, b: int) -> list[int]:
    mod = 1_000_000_007
    # ways[x][y]: paths from (0, 0) to (x, y)
    ways = [[0] * h for _ in range(w)]
    ways[0][0] = 1
    for x in range(1, w):
        for y in range(h):
            from_below = ways[x - 1][y - 1] if y > 0 else 0
            from_same = ways[x - 1][y]
            from_above = ways[x - 1][y + 1] if y + 1 < h else 0
            ways[x][y] = (from_below + from_same + from_above) % mod
    # back[col][row]: paths from (col, row) to (w - 1, 0)
    back = [[0] * h for _ in range(w)]
    back[w - 1][0] = 1
    for col in range(w - 2, -1, -1):
        for row in range(h):
            to_below = back[col + 1][row - 1] if row > 0 else 0
            to_same = back[col + 1][row]
            to_above = back[col + 1][row + 1] if row + 1 < h else 0
            back[col][row] = (to_below + to_same + to_above) % mod
    arriving = ways[a][b]
    leaving = back[a][b]
    through = arriving * leaving % mod  # any way in joins any way out
    return [ways[w - 1][0], through]
