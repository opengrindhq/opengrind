def count_true(exp: str) -> int:
    # Wrong on purpose: XOR is counted true when either side is true, the way OR is.
    MOD = 1000000007
    vals = exp[0::2]
    ops = exp[1::2]
    n = len(vals)
    T = [[0] * n for _ in range(n)]
    F = [[0] * n for _ in range(n)]
    for i in range(n):
        if vals[i] == 'T':
            T[i][i] = 1
        else:
            F[i][i] = 1
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            for k in range(i, j):
                lt, lf = T[i][k], F[i][k]
                rt, rf = T[k + 1][j], F[k + 1][j]
                total = (lt + lf) * (rt + rf)
                if ops[k] == '&':
                    t = lt * rt
                elif ops[k] == '|':
                    t = total - lf * rf
                else:
                    t = lt * rt + lt * rf + lf * rt
                T[i][j] = (T[i][j] + t) % MOD
                F[i][j] = (F[i][j] + total - t) % MOD
    return T[0][n - 1]
