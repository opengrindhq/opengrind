def num_points(darts, r):
    # Wrong on purpose: the board's centre is only ever put on a dart.
    best = 0
    for cx, cy in darts:
        count = sum((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r for x, y in darts)
        best = max(best, count)
    return best
