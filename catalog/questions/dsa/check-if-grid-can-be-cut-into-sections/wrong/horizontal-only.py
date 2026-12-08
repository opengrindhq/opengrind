def check_valid_cuts(n: int, rectangles: list[list[int]]) -> bool:
    # Wrong on purpose: only horizontal lines are considered.
    blocks = sorted(rectangles, key=lambda block: block[1])
    furthest = blocks[0][3]
    places = 0
    for block in blocks[1:]:
        if block[1] >= furthest:
            places += 1
        furthest = max(furthest, block[3])
    return places >= 2
