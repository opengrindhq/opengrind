def grid_game(grid: list[list[int]]) -> int:
    top, bottom = grid
    n = len(top)
    # The first robot drops from the top row to the bottom row at column j. The second robot then
    # gets the larger of: the top points right of j, or the bottom points left of j.
    top_right = sum(top)
    bottom_left = 0
    best = None
    for j in range(n):
        top_right -= top[j]
        second = max(top_right, bottom_left)
        if best is None or second < best:
            best = second
        bottom_left += bottom[j]
    return best
