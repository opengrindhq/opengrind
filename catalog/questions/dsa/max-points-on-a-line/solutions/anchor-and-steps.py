from math import gcd


def max_points(points: list[list[int]]) -> int:
    n = len(points)
    best = min(n, 2)
    for i in range(n):
        x1, y1 = points[i]
        steps: dict[tuple[int, int], int] = {}
        for j in range(n):
            if j == i:
                continue
            x2, y2 = points[j]
            dx, dy = x2 - x1, y2 - y1
            # A line runs both ways: turn the step to point right, or straight up.
            if dx < 0 or (dx == 0 and dy < 0):
                dx, dy = -dx, -dy
            g = gcd(abs(dx), abs(dy))
            # Dividing by the common factor gives every point on one line the same key.
            key = (dx // g, dy // g)
            steps[key] = steps.get(key, 0) + 1
        if steps:
            most = max(steps.values())
            through = most + 1  # the anchor is on the line too
            best = max(best, through)
    return best
