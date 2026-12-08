from itertools import groupby

MOD = 1_000_000_007


def possible_string_count(word, k):
    # Reads the rule as "more than k letters", so a text with exactly k letters is dropped.
    return count_more_than(word, k)


def count_more_than(word, k):
    runs = [len(list(g)) for _, g in groupby(word)]
    total = 1
    for length in runs:
        total = total * length % MOD
    r = len(runs)
    if r > k:
        return total
    K = k + 1 - r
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

    Q = [0] * K
    Q[0] = 1
    for length in runs:
        if length >= K:
            continue
        Q = Q[:length] + [(Q[j] - Q[j - length]) % MOD for j in range(length, K)]
    short = 0
    for j in range(K):
        short = (short + Q[j] * comb(K - 1 - j + r, r)) % MOD
    return (total - short) % MOD
