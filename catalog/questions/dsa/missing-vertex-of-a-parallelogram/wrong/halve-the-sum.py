def missing_vertex(x1: int, y1: int, x2: int, y2: int, x3: int, y3: int) -> list[int]:
    # Wrong on purpose: the midpoint is found by integer halving, which rounds down for odd sums.
    mx = (x1 + x3) // 2
    my = (y1 + y3) // 2
    return [2 * mx - x2, 2 * my - y2]
