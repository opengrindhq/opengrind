def min_rectangles_to_cover_points(points: list[list[int]], w: int) -> int:
    remaining = points
    count = 0
    while remaining:
        # Read every point left to find the smallest x.
        start = min(point[0] for point in remaining)
        reach = start + w
        covered = []
        kept = []
        for point in remaining:
            if point[0] <= reach:
                covered.append(point)
            else:
                kept.append(point)
        remaining = kept
        count += 1
    return count
