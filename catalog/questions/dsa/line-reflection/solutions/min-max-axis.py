def has_reflection_line(points: list[list[int]]) -> bool:
    seen = {(x, y) for x, y in points}
    lo = min(x for x, _ in points)
    hi = max(x for x, _ in points)
    total = lo + hi  # a point's x and its mirror's x add up to this
    line = total / 2  # where the line stands; the checks only need total
    for x, y in points:
        mirror = total - x
        if (mirror, y) not in seen:
            return False
    return True
