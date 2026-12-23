def find_min_arrow_shots(points: list[list[int]]) -> int:
    ordered = sorted(points, key=lambda p: p[1])
    arrows = 0
    last_shot = None
    for start, end in ordered:
        # Every balloon from here on ends at last_shot or later, so its start decides.
        if last_shot is None or start > last_shot:
            arrows += 1
            last_shot = end
    return arrows
