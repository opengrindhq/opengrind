def circle_intersections(cases: list[list[int]]) -> list[str]:
    out = []
    for x1, y1, x2, y2, r1, r2 in cases:
        dx = x2 - x1
        dy = y2 - y1
        d2 = dx * dx + dy * dy
        nearest2 = (r1 - r2) ** 2
        farthest2 = (r1 + r2) ** 2
        answer = 'YES' if nearest2 <= d2 <= farthest2 else 'NO'
        out.append(answer)
    return out
