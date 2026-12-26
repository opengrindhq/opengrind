def number_of_boomerangs(points):
    total = 0
    for x1, y1 in points:
        groups = {}
        for x2, y2 in points:
            dx, dy = x1 - x2, y1 - y2
            d = dx * dx + dy * dy
            groups[d] = groups.get(d, 0) + 1
        # A group of m equally distant points gives m * (m - 1) ordered pairs.
        pairs = 0
        for m in groups.values():
            pairs += m * (m - 1)
        total += pairs
    return total
