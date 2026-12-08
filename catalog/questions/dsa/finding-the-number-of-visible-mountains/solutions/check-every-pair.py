def visible_mountains(peaks: list[list[int]]) -> int:
    visible = 0
    for i, (x, y) in enumerate(peaks):
        hidden = any(j != i and abs(x - px) + y <= py for j, (px, py) in enumerate(peaks))
        if not hidden:
            visible += 1
    return visible
