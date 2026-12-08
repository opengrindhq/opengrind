def find_min_arrow_shots(points: list[list[int]]) -> int:
    # Wrong on purpose: a balloon that starts exactly at the last shot is counted as missed.
    arrows = 0
    last_shot = None
    for start, end in sorted(points, key=lambda p: p[1]):
        if last_shot is None or start >= last_shot:
            arrows += 1
            last_shot = end
    return arrows
