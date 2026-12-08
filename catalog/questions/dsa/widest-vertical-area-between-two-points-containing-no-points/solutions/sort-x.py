def max_width_of_vertical_area(points):
    xs = sorted(p[0] for p in points)
    return max(xs[i] - xs[i - 1] for i in range(1, len(xs)))
