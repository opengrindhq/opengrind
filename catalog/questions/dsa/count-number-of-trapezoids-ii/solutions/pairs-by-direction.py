from math import gcd
from collections import defaultdict


def count_trapezoids(points: list[list[int]]) -> int:
    # Segments grouped by direction, then by the line they sit on.
    lines = defaultdict(lambda: defaultdict(int))
    # Segments grouped by midpoint (sum of endpoints), then by direction.
    mids = defaultdict(lambda: defaultdict(int))
    n = len(points)
    for i in range(n):
        x1, y1 = points[i]
        for j in range(i + 1, n):
            x2, y2 = points[j]
            dx, dy = x2 - x1, y2 - y1
            if dx < 0 or (dx == 0 and dy < 0):
                dx, dy = -dx, -dy
            g = gcd(abs(dx), abs(dy))
            dx //= g
            dy //= g
            # Every point on the line through (x1, y1) with this direction gives the same value here.
            c = dy * x1 - dx * y1
            lines[(dx, dy)][c] += 1
            mids[(x1 + x2, y1 + y2)][(dx, dy)] += 1
    total = 0
    for by_line in lines.values():
        t = sum(by_line.values())
        same = sum(v * v for v in by_line.values())
        total += (t * t - same) // 2
    for by_dir in mids.values():
        t = sum(by_dir.values())
        same = sum(v * v for v in by_dir.values())
        total -= (t * t - same) // 2
    return total
