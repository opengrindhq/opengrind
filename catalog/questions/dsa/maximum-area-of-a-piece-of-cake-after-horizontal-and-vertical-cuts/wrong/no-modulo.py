def max_area(h, w, horizontal_cuts, vertical_cuts):
    # Wrong on purpose: the product is returned without the modulo.
    def widest_gap(length, cuts):
        points = [0] + sorted(cuts) + [length]
        return max(b - a for a, b in zip(points, points[1:]))

    return widest_gap(h, horizontal_cuts) * widest_gap(w, vertical_cuts)
