def check_valid_cuts(n: int, rectangles: list[list[int]]) -> bool:
    # Wrong on purpose: each block is compared only with the one just before it in start order.
    for lo, hi in ((0, 2), (1, 3)):
        blocks = sorted(rectangles, key=lambda block: block[lo])
        places = 0
        for i in range(1, len(blocks)):
            previous, block = blocks[i - 1], blocks[i]
            if previous[hi] <= block[lo]:
                places += 1
        if places >= 2:
            return True
    return False
