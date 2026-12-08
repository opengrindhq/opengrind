def max_rectangle_area(x_coord, y_coord):
    # Wrong on purpose: only points strictly inside block a rectangle, so a point on an edge is ignored.
    pts = list(zip(x_coord, y_coord))
    present = set(pts)
    best = -1
    for ax, ay in pts:
        for bx, by in pts:
            if ax < bx and ay < by and (ax, by) in present and (bx, ay) in present:
                if not any(ax < px < bx and ay < py < by for px, py in pts):
                    best = max(best, (bx - ax) * (by - ay))
    return best
