def count_good_rectangles(rectangles: list[list[int]]) -> int:
    best = 0
    count = 0
    for length, width in rectangles:
        side = min(length, width)
        if side > best:
            best = side
            count = 1
        elif side == best:
            count += 1
    return count
