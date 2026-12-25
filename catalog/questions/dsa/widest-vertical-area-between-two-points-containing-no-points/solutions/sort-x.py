def max_width_of_vertical_area(points: list[list[int]]) -> int:
    xs = sorted(p[0] for p in points)  # y never matters
    best = 0
    for i in range(1, len(xs)):
        left, right = xs[i - 1], xs[i]
        gap = right - left  # neighbours in order, so nothing is between them
        best = max(best, gap)
    return best
