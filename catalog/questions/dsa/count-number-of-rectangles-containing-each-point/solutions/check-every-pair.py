def count_rectangles(rectangles, points):
    return [sum(1 for l, h in rectangles if x <= l and y <= h) for x, y in points]
