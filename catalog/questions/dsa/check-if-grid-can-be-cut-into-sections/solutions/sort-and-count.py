def check_valid_cuts(n: int, rectangles: list[list[int]]) -> bool:
    def lines_between(lo: int, hi: int) -> int:
        # Count the places along one direction where a line fits: every block so far ends before the next one starts.
        blocks = sorted(rectangles, key=lambda block: block[lo])
        furthest = blocks[0][hi]
        places = 0
        for block in blocks[1:]:
            if block[lo] >= furthest:
                places += 1
            furthest = max(furthest, block[hi])
        return places

    return lines_between(0, 2) >= 2 or lines_between(1, 3) >= 2
