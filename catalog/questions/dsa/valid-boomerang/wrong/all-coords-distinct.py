def is_boomerang(points):
    # Wrong on purpose: asks for all three x values to differ and all three y values to differ.
    xs = [p[0] for p in points]
    ys = [p[1] for p in points]
    return len(set(xs)) == 3 and len(set(ys)) == 3
