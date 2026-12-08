NEG = -(1 << 62)


def max_score(points, m):
    n = len(points)
    cap = m + 1  # a cell needing more than m visits can never be satisfied; capping keeps sums small
    top = max(points)
    pm1 = [p - 1 for p in points]

    def feasible(target):
        # visits each cell needs: its target score divided by its points, rounded up
        need = [min(cap, (target + q) // p) for p, q in zip(points, pm1)]
        # bounces still needed per cell: a cell at or after the end also gets one visit from the
        # walk coming back (the last cell never does), and the walk's first visit covers one more
        wgt = [v - 2 if v > 2 else 0 for v in need]
        wgt[n - 1] = need[n - 1] - 1 if need[n - 1] > 1 else 0
        # su[i]: heaviest independent set on [i, n-1] when cell i is not chosen; sc[i]: when it is
        su = [0] * (n + 1)
        sc = [NEG] * (n + 1)
        nu, nc = 0, NEG
        for i in range(n - 1, -1, -1):
            nu, nc = (nu if nu > nc else nc), wgt[i] + nu
            su[i] = nu
            sc[i] = nc
        # the walk ends at cell e: moves = (2n - 1 - e) + 2 * (bounces), bounces = heaviest set
        pu, pc = 0, NEG  # prefix [0, e-1] with weights need - 1, cell e-1 not chosen / chosen
        base = 2 * n - 1
        for e in range(n):
            mw = max(pu + max(su[e], sc[e]), pc + su[e])
            if base - e + 2 * mw <= m:
                return True
            v = need[e]
            ae = v - 1 if v > 1 else 0
            pu, pc = max(pu, pc), pu + ae
        return False

    lo, hi = 0, m * top // n + 1  # the lowest score never exceeds the average, so hi is out of reach
    while hi - lo > 1:
        mid = (lo + hi) // 2
        if feasible(mid):
            lo = mid
        else:
            hi = mid
    return lo
