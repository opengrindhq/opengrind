def visible_mountains(peaks: list[list[int]]) -> int:
    # Wrong on purpose: equal left ends keep the shorter base first, so the longer one is not seen as hiding it.
    bases = sorted((x - y, x + y) for x, y in peaks)
    visible = 0
    furthest = 0
    for left, right in bases:
        if right > furthest:
            visible += 1
        furthest = max(furthest, right)
    return visible
