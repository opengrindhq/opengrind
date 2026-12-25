def is_reachable_at_time(sx: int, sy: int, fx: int, fy: int, t: int) -> bool:
    cells = {(sx, sy)}
    for _ in range(t):
        cells = {
            (x + step_x, y + step_y)
            for x, y in cells
            for step_x in (-1, 0, 1)
            for step_y in (-1, 0, 1)
            if step_x or step_y
        }
    return (fx, fy) in cells
