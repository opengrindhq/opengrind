def slope_extremes(points: list[list[int]]) -> list[int]:
    def pair(i: int) -> tuple[int, int]:
        # The slope as (rise, run), with the run always positive.
        dx = points[i + 1][0] - points[i][0]
        dy = points[i + 1][1] - points[i][1]
        return (dy, dx) if dx > 0 else (-dy, -dx)

    hi = lo = 0
    hi_dy, hi_dx = pair(0)
    lo_dy, lo_dx = hi_dy, hi_dx
    for i in range(1, len(points) - 1):
        dy, dx = pair(i)
        # dy / dx > hi_dy / hi_dx exactly when the cross products compare that way (both runs are positive).
        if dy * hi_dx > hi_dy * dx:
            hi, hi_dy, hi_dx = i, dy, dx
        if dy * lo_dx < lo_dy * dx:
            lo, lo_dy, lo_dx = i, dy, dx
    return [hi, lo]
