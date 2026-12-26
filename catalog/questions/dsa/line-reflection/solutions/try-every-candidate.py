def has_reflection_line(points: list[list[int]]) -> bool:
    seen = {(x, y) for x, y in points}
    first_x = points[0][0]
    for other_x, _ in points:
        total = first_x + other_x
        line = total / 2  # where this line stands; the checks only need total
        matched = 0
        for x, y in points:
            mirror = total - x
            if (mirror, y) not in seen:
                break
            matched += 1
        if matched == len(points):
            return True
    return False
