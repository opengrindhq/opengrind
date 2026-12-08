def circle_intersections(cases: list[list[int]]) -> list[str]:
    out = []
    for x1, y1, x2, y2, r1, r2 in cases:
        d2 = (x1 - x2) ** 2 + (y1 - y2) ** 2
        out.append('YES' if (r1 - r2) ** 2 <= d2 <= (r1 + r2) ** 2 else 'NO')
    return out
