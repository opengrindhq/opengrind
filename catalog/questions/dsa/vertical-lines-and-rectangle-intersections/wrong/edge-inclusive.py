from bisect import bisect_left


def count_intersections(lines: list[int], rects: list[list[int]]) -> int:
    # Wrong on purpose: the left search includes lines exactly on the left side.
    xs = sorted(lines)
    total = 0
    for x1, _y1, x2, _y2 in rects:
        total += 2 * (bisect_left(xs, x2) - bisect_left(xs, x1))
    return total
