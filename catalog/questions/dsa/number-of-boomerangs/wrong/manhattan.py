def number_of_boomerangs(points):
    # Wrong on purpose: measures the walk along the grid instead of the straight line.
    total = 0
    for x1, y1 in points:
        groups = {}
        for x2, y2 in points:
            d = abs(x1 - x2) + abs(y1 - y2)
            groups[d] = groups.get(d, 0) + 1
        for m in groups.values():
            total += m * (m - 1)
    return total
