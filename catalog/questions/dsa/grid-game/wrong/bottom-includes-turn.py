def grid_game(grid: list[list[int]]) -> int:
    top, bottom = grid
    n = len(top)
    top_right = sum(top)
    bottom_left = 0
    best = None
    for j in range(n):
        top_right -= top[j]
        # Off by one: the bottom cell under the turn is counted before the comparison.
        bottom_left += bottom[j]
        second = max(top_right, bottom_left)
        if best is None or second < best:
            best = second
    return best
