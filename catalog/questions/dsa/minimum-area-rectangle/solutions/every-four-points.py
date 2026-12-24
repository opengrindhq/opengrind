def min_area_rect(points):
    n = len(points)
    best = None
    for a in range(n - 3):
        for b in range(a + 1, n - 2):
            for c in range(b + 1, n - 1):
                for d in range(c + 1, n):
                    xs = sorted([points[a][0], points[b][0], points[c][0], points[d][0]])
                    ys = sorted([points[a][1], points[b][1], points[c][1], points[d][1]])
                    width, height = xs[2] - xs[0], ys[2] - ys[0]
                    # Two x values, each used by two corners, and two y values, each used by two corners.
                    pairs_up = xs[0] == xs[1] and xs[2] == xs[3] and ys[0] == ys[1] and ys[2] == ys[3]
                    area = width * height
                    if pairs_up and area > 0 and (best is None or area < best):
                        best = area
    return 0 if best is None else best
