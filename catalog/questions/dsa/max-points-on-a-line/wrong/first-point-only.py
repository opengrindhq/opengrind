from math import gcd


def max_points(points: list[list[int]]) -> int:
    # Wrong on purpose: only the first point is ever used as the anchor.
    n = len(points)
    best = min(n, 2)
    for i in range(1):
        x1, y1 = points[i]
        steps: dict[tuple[int, int], int] = {}
        for j in range(n):
            x2, y2 = points[j]
            if j == i:
                continue
            dx, dy = x2 - x1, y2 - y1
            if dx < 0 or (dx == 0 and dy < 0):
                dx, dy = -dx, -dy
            g = gcd(abs(dx), abs(dy))
            key = (dx // g, dy // g)
            count = steps.get(key, 0) + 1
            steps[key] = count
        if steps:
            most = max(steps.values())
            through = most + 1  # the anchor is on the line too
            best = max(best, through)
    return best
