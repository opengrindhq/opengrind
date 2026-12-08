def min_rectangles_to_cover_points(points: list[list[int]], w: int) -> int:
    # Wrong on purpose: a rectangle is taken to stop just short of its right edge.
    xs = sorted(x for x, _ in points)
    count = 0
    reach = -1
    for x in xs:
        if x >= reach:
            count += 1
            reach = x + w
    return count
