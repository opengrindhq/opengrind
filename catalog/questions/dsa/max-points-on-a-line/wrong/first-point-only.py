from math import gcd


def max_points(points: list[list[int]]) -> int:
    # Wrong on purpose: only the first point is ever used as the anchor.
    n = len(points)
    best = min(n, 2)
    for i in range(1):
        x1, y1 = points[i]
        steps: dict[tuple[int, int], int] = {}
        for j in range(n):
            if j == i:
                continue
            dx, dy = points[j][0] - x1, points[j][1] - y1
            if dx < 0 or (dx == 0 and dy < 0):
                dx, dy = -dx, -dy
            g = gcd(abs(dx), abs(dy))
            key = (dx // g, dy // g)
            steps[key] = steps.get(key, 0) + 1
        if steps:
            best = max(best, max(steps.values()) + 1)
    return best
