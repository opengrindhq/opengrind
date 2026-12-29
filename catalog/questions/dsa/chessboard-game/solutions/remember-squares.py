JUMPS = [(-2, 1), (-2, -1), (1, -2), (-1, -2)]


def winners(xs: list[int], ys: list[int]) -> list[str]:
    known = [[None] * 16 for _ in range(16)]
    return ["First" if wins(x, y, known) else "Second" for x, y in zip(xs, ys)]


def wins(x, y, known):
    # True when the player about to move from (x, y) can force a win.
    if known[x][y] is not None:
        return known[x][y]
    moves = [(dx, dy) for dx, dy in JUMPS if 1 <= x + dx <= 15 and 1 <= y + dy <= 15]
    for dx, dy in moves:
        nx, ny = x + dx, y + dy
        if not wins(nx, ny, known):
            can_win = True
            break
    else:
        can_win = False
    known[x][y] = can_win
    return can_win
