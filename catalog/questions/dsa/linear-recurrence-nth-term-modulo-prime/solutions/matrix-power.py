def nth_term(n: int) -> int:
    MOD = 10**9 + 7

    def mul(x, y):
        return [[(x[0][0] * y[0][0] + x[0][1] * y[1][0]) % MOD, (x[0][0] * y[0][1] + x[0][1] * y[1][1]) % MOD],
                [(x[1][0] * y[0][0] + x[1][1] * y[1][0]) % MOD, (x[1][0] * y[0][1] + x[1][1] * y[1][1]) % MOD]]

    result = [[1, 0], [0, 1]]
    base = [[2, 3], [1, 0]]
    e = n - 1
    while e:
        if e & 1:
            result = mul(result, base)
        base = mul(base, base)
        e >>= 1
    # The pair (F(n), F(n-1)) is the table to the power n-1 applied to (1, 1).
    return (result[0][0] + result[0][1]) % MOD
