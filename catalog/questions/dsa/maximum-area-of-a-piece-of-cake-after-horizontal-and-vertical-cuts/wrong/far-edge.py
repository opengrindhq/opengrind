def max_area(h, w, horizontal_cuts, vertical_cuts):
    # Wrong on purpose: the strip between the last cut and the far edge is never measured.
    def widest_gap(cuts):
        points = [0] + sorted(cuts)
        return max(b - a for a, b in zip(points, points[1:]))

    return widest_gap(horizontal_cuts) * widest_gap(vertical_cuts) % (10**9 + 7)
