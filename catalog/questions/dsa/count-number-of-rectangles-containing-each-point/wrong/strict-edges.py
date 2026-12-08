def count_rectangles(rectangles, points):
    # Wrong on purpose: a point on a rectangle's edge is counted as outside it.
    return [sum(1 for l, h in rectangles if x < l and y < h) for x, y in points]
