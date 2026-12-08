MOD = 1_000_000_007


def count_great_arrays(n: int, m: int, k: int) -> int:
    size = m + 1
    # Pascal's triangle modulo MOD, up to m.
    c = [[0] * (size + 1) for _ in range(size + 1)]
    for i in range(size + 1):
        c[i][0] = 1
        for j in range(1, i + 1):
            c[i][j] = (c[i - 1][j - 1] + c[i - 1][j]) % MOD

    def binom(a: int, b: int) -> int:
        return c[a][b] if 0 <= b <= a else 0

    # From a value with r set bits to one with q set bits, sharing exactly k bits.
    t = [[binom(r, k) * binom(m - r, q - k) % MOD for q in range(size)] for r in range(size)]

    def mat_mul(a, b):
        res = [[0] * size for _ in range(size)]
        for i in range(size):
            for mid in range(size):
                if a[i][mid]:
                    for j in range(size):
                        res[i][j] += a[i][mid] * b[mid][j]
            for j in range(size):
                res[i][j] %= MOD
        return res

    def mat_vec(a, v):
        return [sum(a[i][j] * v[j] for j in range(size)) % MOD for i in range(size)]

    ways = [1] * size  # arrays of length 1 ending at a value with r set bits
    base = t
    steps = n - 1
    while steps:
        if steps & 1:
            ways = mat_vec(base, ways)
        base = mat_mul(base, base)
        steps >>= 1
    return sum(binom(m, p) * ways[p] for p in range(size)) % MOD
