def slope_extremes(points: list[list[int]]) -> list[int]:
    # Wrong on purpose: replaces the best or worst slope on ties, so the last of equal pairs is returned.
    def pair(i: int) -> tuple[int, int]:
        dx = points[i + 1][0] - points[i][0]
        dy = points[i + 1][1] - points[i][1]
        return (dy, dx) if dx > 0 else (-dy, -dx)

    hi = lo = 0
    hi_dy, hi_dx = pair(0)
    lo_dy, lo_dx = hi_dy, hi_dx
    for i in range(1, len(points) - 1):
        dy, dx = pair(i)
        if dy * hi_dx >= hi_dy * dx:
            hi, hi_dy, hi_dx = i, dy, dx
        if dy * lo_dx <= lo_dy * dx:
            lo, lo_dy, lo_dx = i, dy, dx
    return [hi, lo]
