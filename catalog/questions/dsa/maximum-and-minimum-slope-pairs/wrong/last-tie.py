def slope_extremes(points: list[list[int]]) -> list[int]:
    # Wrong on purpose: replaces a record on a tie, so the last of equal pairs is returned.
    def pair(i: int) -> tuple[int, int]:
        dx = points[i + 1][0] - points[i][0]
        dy = points[i + 1][1] - points[i][1]
        return (dy, dx) if dx > 0 else (-dy, -dx)

    hi = lo = 0
    hi_dy, hi_dx = pair(0)
    lo_dy, lo_dx = hi_dy, hi_dx
    for i in range(1, len(points) - 1):
        dy, dx = pair(i)
        hi_new, hi_old = dy * hi_dx, hi_dy * dx
        if hi_new >= hi_old:
            hi, hi_dy, hi_dx = i, dy, dx
        lo_new, lo_old = dy * lo_dx, lo_dy * dx
        if lo_new <= lo_old:
            lo, lo_dy, lo_dx = i, dy, dx
    return [hi, lo]
