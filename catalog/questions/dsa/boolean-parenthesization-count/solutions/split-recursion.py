def count_true(exp: str) -> int:
    vals = exp[0::2]
    ops = exp[1::2]
    def ways(i, j):
        if i == j:
            return (1, 0) if vals[i] == 'T' else (0, 1)
        t = 0
        f = 0
        for k in range(i, j):
            lt, lf = ways(i, k)
            rt, rf = ways(k + 1, j)
            total = (lt + lf) * (rt + rf)
            if ops[k] == '&':
                a = lt * rt
            elif ops[k] == '|':
                a = total - lf * rf
            else:
                a = lt * rf + lf * rt
            t += a
            f += total - a
        return (t, f)
    return ways(0, len(vals) - 1)[0] % 1000000007
