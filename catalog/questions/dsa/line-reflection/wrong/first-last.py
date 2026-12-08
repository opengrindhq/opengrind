def has_reflection_line(points):
    seen = {(x, y) for x, y in points}
    total = points[0][0] + points[-1][0]
    return all((total - x, y) in seen for x, y in points)
