def has_reflection_line(points):
    seen = {(x, y) for x, y in points}
    first_x = points[0][0]
    for x, _ in points:
        total = first_x + x
        if all((total - px, py) in seen for px, py in points):
            return True
    return False
