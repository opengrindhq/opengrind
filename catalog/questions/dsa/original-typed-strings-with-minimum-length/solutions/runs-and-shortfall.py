from itertools import groupby

MOD = 1_000_000_007


def possible_string_count(word, k):
    runs = [len(list(g)) for _, g in groupby(word)]
    total = 1
    for length in runs:
        total = total * length % MOD
    r = len(runs)
    # Every run keeps at least one letter, so with k or more runs no text is too short.
    if r >= k:
        return total

    # Shorten each run by one, so the lengths are 0 to length-1 and the short texts are those with a sum below k - r.
    K = k - r
    top = k + r + 2
    fact = [1] * (top + 1)
    for i in range(1, top + 1):
        fact[i] = fact[i - 1] * i % MOD
    inv = [1] * (top + 1)
    inv[top] = pow(fact[top], MOD - 2, MOD)
    for i in range(top, 0, -1):
        inv[i - 1] = inv[i] * i % MOD

    def comb(n, c):
        return fact[n] * inv[c] % MOD * inv[n - c] % MOD

    # Q[j] is the number of ways to hit total j with the runs' (1 - x^length) factors, kept below K.
    Q = [0] * K
    Q[0] = 1
    for length in runs:
        if length >= K:
            continue
        Q = Q[:length] + [(Q[j] - Q[j - length]) % MOD for j in range(length, K)]

    # Dividing by (1 - x) r + 1 times adds up the prefixes; that is a binomial for each j.
    short = 0
    for j in range(K):
        short = (short + Q[j] * comb(K - 1 - j + r, r)) % MOD
    return (total - short) % MOD
