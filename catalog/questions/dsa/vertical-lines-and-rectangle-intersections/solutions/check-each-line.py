def count_intersections(lines: list[int], rects: list[list[int]]) -> int:
    total = 0
    for x1, _y1, x2, _y2 in rects:
        for x in lines:
            if x1 < x < x2:
                total += 2
    return total
