def min_cut_cost(n: int, m: int, k: int) -> int:
    # Wrong on purpose: a bar is never kept whole, so even a bar of only kept squares gets cut again.
    memo = {}

    def cut(h, w, kk):
        if kk == 0 or h * w == 1:
            return 0
        key = (h, w, kk)
        if key in memo:
            return memo[key]
        best = None
        for i in range(1, h):
            cost = w * w
            for a in range(0, i * w + 1):
                b = kk - a
                if 0 <= b <= (h - i) * w:
                    v = cost + cut(i, w, a) + cut(h - i, w, b)
                    if best is None or v < best:
                        best = v
        for j in range(1, w):
            cost = h * h
            for a in range(0, h * j + 1):
                b = kk - a
                if 0 <= b <= h * (w - j):
                    v = cost + cut(h, j, a) + cut(h, w - j, b)
                    if best is None or v < best:
                        best = v
        memo[key] = best
        return best

    return cut(n, m, k)
