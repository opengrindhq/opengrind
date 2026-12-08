def has_reflection_line(points):
    xs = {x for x, _ in points}
    total = min(xs) + max(xs)
    return all(total - x in xs for x in xs)
