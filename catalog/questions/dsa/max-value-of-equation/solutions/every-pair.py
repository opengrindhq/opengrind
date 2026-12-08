def find_max_value_of_equation(points: list[list[int]], k: int) -> int:
    best = None
    n = len(points)
    for i in range(n):
        xi, yi = points[i]
        for j in range(i + 1, n):
            xj, yj = points[j]
            if xj - xi > k:
                break
            value = yi + yj + (xj - xi)
            if best is None or value > best:
                best = value
    return best
