MOD = 10**9 + 7


def count_good_subsequences(s: str) -> int:
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    n = len(s)
    fact = [1] * (n + 1)
    for i in range(1, n + 1):
        fact[i] = fact[i - 1] * i % MOD
    inv = [1] * (n + 1)
    inv[n] = pow(fact[n], MOD - 2, MOD)
    for i in range(n, 0, -1):
        inv[i - 1] = inv[i] * i % MOD
    m = max(counts.values())
    prod = [1] * (m + 1)
    for c in counts.values():
        for f in range(1, c + 1):
            binom = fact[c] * inv[f] % MOD * inv[c - f] % MOD
            prod[f] = prod[f] * (1 + binom) % MOD
    total = 0
    for f in range(1, m + 1):
        total = (total + prod[f] - 1) % MOD
    return total
