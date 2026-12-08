MOD = 10**9 + 7


def max_area(h, w, horizontal_cuts, vertical_cuts):
    # Wrong on purpose: the gaps are taken in the order the cuts were given.
    def widest_gap(length, cuts):
        points = [0] + cuts + [length]
        return max(b - a for a, b in zip(points, points[1:]))

    return widest_gap(h, horizontal_cuts) * widest_gap(w, vertical_cuts) % MOD
