from bisect import bisect_left, bisect_right


def count_intersections(lines: list[int], rects: list[list[int]]) -> int:
    xs = sorted(lines)
    total = 0
    for x1, _y1, x2, _y2 in rects:
        inside = bisect_left(xs, x2) - bisect_right(xs, x1)
        total += 2 * inside
    return total
