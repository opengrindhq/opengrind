def count_k_reducible_numbers(s: str, k: int) -> int:
    MOD = 10**9 + 7
    L = len(s)
    # steps[c]: steps a count c needs to reach 1 (1 needs none).
    steps = [0] * (L + 1)
    for c in range(2, L + 1):
        steps[c] = 1 + steps[bin(c).count("1")]
    # Pascal's triangle of binomial coefficients, modulo MOD.
    C = [[0] * (L + 1) for _ in range(L + 1)]
    for i in range(L + 1):
        C[i][0] = 1
        for j in range(1, i + 1):
            C[i][j] = (C[i - 1][j - 1] + C[i - 1][j]) % MOD
    # counts[c]: numbers below n with exactly c one bits. Where s has a 1, put a 0 there and let the bits after it be free.
    counts = [0] * (L + 1)
    ones = 0
    for i, ch in enumerate(s):
        if ch == "1":
            rest = L - i - 1
            for t in range(rest + 1):
                counts[ones + t] = (counts[ones + t] + C[rest][t]) % MOD
            ones += 1
    # A number above 1 spends one step becoming its count, so that count may use at most k - 1 steps.
    return sum(counts[c] for c in range(1, L + 1) if steps[c] <= k - 1) % MOD
