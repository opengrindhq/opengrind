JUMPS = [(-2, 1), (-2, -1), (1, -2), (-1, -2)]


def winners(xs: list[int], ys: list[int]) -> list[str]:
    return ["First" if wins(x, y) else "Second" for x, y in zip(xs, ys)]


def wins(x, y):
    # True when the player about to move from (x, y) can force a win.
    moves = [(dx, dy) for dx, dy in JUMPS if 1 <= x + dx <= 15 and 1 <= y + dy <= 15]
    for dx, dy in moves:
        nx, ny = x + dx, y + dy
        if not wins(nx, ny):
            can_win = True
            return can_win
    can_win = False
    return can_win
