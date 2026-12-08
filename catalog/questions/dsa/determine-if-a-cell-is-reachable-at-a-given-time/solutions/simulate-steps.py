def is_reachable_at_time(sx: int, sy: int, fx: int, fy: int, t: int) -> bool:
    cells = {(sx, sy)}
    for _ in range(t):
        cells = {
            (x + dx, y + dy)
            for x, y in cells
            for dx in (-1, 0, 1)
            for dy in (-1, 0, 1)
            if dx or dy
        }
    return (fx, fy) in cells
