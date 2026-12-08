def has_reflection_line(points):
    seen = {(x, y) for x, y in points}
    total = min(x for x, _ in points) + max(x for x, _ in points)
    return all((total - x, y) in seen for x, y in points)
