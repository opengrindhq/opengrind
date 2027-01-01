def count_good_rectangles(rectangles: list[list[int]]) -> int:
    sides = []
    for length, width in rectangles:
        side = min(length, width)
        sides.append(side)
    best = max(sides)
    count = 0
    for side in sides:
        if side == best:
            count += 1
    return count
