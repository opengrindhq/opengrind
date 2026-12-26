def check_valid_cuts(n: int, rectangles: list[list[int]]) -> bool:
    def lines_between(lo: int, hi: int) -> int:
        # Count the places along one direction where a line fits: every earlier block has ended by the time the next one starts.
        blocks = sorted(rectangles, key=lambda block: block[lo])
        places = 0
        block, furthest = blocks[0], blocks[0][hi]
        for block in blocks[1:]:
            start, reached = block[lo], furthest
            if start >= reached:
                places += 1
            furthest = max(reached, block[hi])
        return places

    return lines_between(0, 2) >= 2 or lines_between(1, 3) >= 2
