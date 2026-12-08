def max_width_of_vertical_area(points):
    xs = sorted(p[0] for p in points)
    if len(xs) < 2:
        return 0
    return max(xs[1] - xs[0], xs[-1] - xs[-2])
