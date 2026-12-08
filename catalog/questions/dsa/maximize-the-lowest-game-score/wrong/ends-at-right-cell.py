NEG = -(1 << 62)


def max_score(points, m):
    n = len(points)
    cap = m + 1
    top = max(points)
    pm1 = [p - 1 for p in points]

    def feasible(target):
        need = [min(cap, (target + q) // p) for p, q in zip(points, pm1)]
        wgt = [v - 2 if v > 2 else 0 for v in need]
        wgt[n - 1] = need[n - 1] - 1 if need[n - 1] > 1 else 0
        su = [0] * (n + 1)
        sc = [NEG] * (n + 1)
        nu, nc = 0, NEG
        for i in range(n - 1, -1, -1):
            nu, nc = (nu if nu > nc else nc), wgt[i] + nu
            su[i] = nu
            sc[i] = nc
        pu, pc = 0, NEG
        base = 2 * n - 1
        for e in range(n):
            mw = max(pu + max(su[e], sc[e]), pc + su[e])
            # Wrong on purpose: only a walk that comes back to the right-hand end is ever tried.
            if e == n - 1 and base - e + 2 * mw <= m:
                return True
            v = need[e]
            ae = v - 1 if v > 1 else 0
            pu, pc = max(pu, pc), pu + ae
        return False

    lo, hi = 0, m * top // n + 1
    while hi - lo > 1:
        mid = (lo + hi) // 2
        if feasible(mid):
            lo = mid
        else:
            hi = mid
    return lo
