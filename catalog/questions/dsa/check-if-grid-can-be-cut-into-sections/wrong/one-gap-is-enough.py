def check_valid_cuts(n: int, rectangles: list[list[int]]) -> bool:
    # Wrong on purpose: one line anywhere is taken to mean two lines are possible.
    def lines_between(lo: int, hi: int) -> int:
        blocks = sorted(rectangles, key=lambda block: block[lo])
        furthest = blocks[0][hi]
        places = 0
        for block in blocks[1:]:
            if block[lo] >= furthest:
                places += 1
            furthest = max(furthest, block[hi])
        return places

    return lines_between(0, 2) >= 1 or lines_between(1, 3) >= 1
