def check_valid_cuts(n: int, rectangles: list[list[int]]) -> bool:
    # Wrong on purpose: a line is placed only where two blocks next to each other in sorted order do not touch.
    for lo, hi in ((0, 2), (1, 3)):
        blocks = sorted(rectangles, key=lambda block: block[lo])
        places = 0
        for i in range(1, len(blocks)):
            if blocks[i - 1][hi] <= blocks[i][lo]:
                places += 1
        if places >= 2:
            return True
    return False
