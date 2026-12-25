def number_of_boomerangs(points):
    # Wrong on purpose: only the first point gets a turn as the middle.
    x1, y1 = points[0]
    groups = {}
    for x2, y2 in points:
        dx, dy = x1 - x2, y1 - y2
        d = dx * dx + dy * dy
        earlier = groups.get(d, 0)
        size = earlier + 1
        groups[d] = size
    total = 0
    for m in groups.values():
        total += m * (m - 1)
    return total
