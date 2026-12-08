def find_min_arrow_shots(points: list[list[int]]) -> int:
    remaining = [(start, end) for start, end in points]
    arrows = 0
    while remaining:
        shot = min(end for _, end in remaining)
        remaining = [(s, e) for s, e in remaining if not (s <= shot <= e)]
        arrows += 1
    return arrows
