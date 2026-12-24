def find_max_value_of_equation(points: list[list[int]], k: int) -> int:
    best = None
    n = len(points)
    for i in range(n):
        xi, yi = points[i]
        for j in range(i + 1, n):
            xj, yj = points[j]
            gap = xj - xi
            if gap > k:
                break  # x only grows, so every later point is too far as well
            value = yi + yj + gap
            if best is None or value > best:
                best = value
    return best
