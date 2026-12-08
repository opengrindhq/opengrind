def count_good_rectangles(rectangles: list[list[int]]) -> int:
    # Wrong on purpose: a new biggest side does not reset the count of the rectangles already counted.
    best = 0
    count = 0
    for length, width in rectangles:
        side = min(length, width)
        if side > best:
            best = side
        if side == best:
            count += 1
    return count
