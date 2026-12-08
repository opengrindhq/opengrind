def number_of_boomerangs(points):
    total = 0
    for x1, y1 in points:
        groups = {}
        for x2, y2 in points:
            d = (x1 - x2) ** 2 + (y1 - y2) ** 2
            groups[d] = groups.get(d, 0) + 1
        # Each group of m equally distant points gives m * (m - 1) ordered pairs.
        for m in groups.values():
            total += m * (m - 1)
    return total
