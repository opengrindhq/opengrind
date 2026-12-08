MOD = 10**9 + 7


def max_area(h, w, horizontal_cuts, vertical_cuts):
    def widest_gap(length, cuts):
        points = [0, length] + cuts
        best = 0
        for c in cuts + [length]:
            nearest_before = max(p for p in points if p < c)
            best = max(best, c - nearest_before)
        return best

    return widest_gap(h, horizontal_cuts) * widest_gap(w, vertical_cuts) % MOD
