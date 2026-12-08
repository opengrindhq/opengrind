def find_max_value_of_equation(points: list[list[int]], k: int) -> int:
    # Wrong on purpose: only ever pairs a point with the one just before it.
    best = None
    for j in range(1, len(points)):
        xi, yi = points[j - 1]
        xj, yj = points[j]
        if xj - xi <= k:
            value = yi + yj + (xj - xi)
            if best is None or value > best:
                best = value
    return best
