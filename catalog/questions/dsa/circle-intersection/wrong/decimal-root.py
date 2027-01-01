import math


def circle_intersections(cases: list[list[int]]) -> list[str]:
    # Wrong on purpose: the decimal square root rounds, so a gap a hair longer than the reach looks like a touch.
    out = []
    for x1, y1, x2, y2, r1, r2 in cases:
        distance = math.sqrt((x1 - x2) ** 2 + (y1 - y2) ** 2)
        out.append('YES' if abs(r1 - r2) <= distance <= r1 + r2 else 'NO')
    return out
