from math import gcd
from collections import defaultdict


def count_trapezoids(points: list[list[int]]) -> int:
    # Segments grouped by direction, then by the line they sit on.
    lines = defaultdict(lambda: defaultdict(int))
    # Segments grouped by middle (the ends added up), then by direction.
    mids = defaultdict(lambda: defaultdict(int))
    n = len(points)
    for i in range(n - 1):
        x1, y1 = points[i]
        for j in range(i + 1, n):
            x2, y2 = points[j]
            across, up = x2 - x1, y2 - y1
            # Point every segment to the right, or straight up.
            if across < 0 or (across == 0 and up < 0):
                across, up = -across, -up
            g = gcd(abs(across), abs(up))
            way = (across // g, up // g)
            # Every point on the line through (x1, y1) with this direction gives the same value here.
            line = way[1] * x1 - way[0] * y1
            by_line = lines[way]
            by_line[line] += 1
            mids[(x1 + x2, y1 + y2)][way] += 1
    counted = 0
    # Two segments with one direction on different lines are the parallel sides of a shape.
    for direction, line_counts in lines.items():
        segments = sum(line_counts.values())
        same_line = sum(k * k for k in line_counts.values())
        pairs = (segments * segments - same_line) // 2
        counted += pairs
    # Two segments that cross at one middle are a parallelogram's diagonals. It was counted twice.
    total = counted
    for middle, way_counts in mids.items():
        crossing = sum(way_counts.values())
        same_way = sum(k * k for k in way_counts.values())
        extra = (crossing * crossing - same_way) // 2
        total -= extra
    return total
