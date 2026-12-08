def count_k_reducible_numbers(s: str, k: int) -> int:
    # Wrong on purpose: also counts n itself, which the statement leaves out.
    MOD = 10**9 + 7
    L = len(s)
    steps = [0] * (L + 1)
    for c in range(2, L + 1):
        steps[c] = 1 + steps[bin(c).count("1")]
    C = [[0] * (L + 1) for _ in range(L + 1)]
    for i in range(L + 1):
        C[i][0] = 1
        for j in range(1, i + 1):
            C[i][j] = (C[i - 1][j - 1] + C[i - 1][j]) % MOD
    counts = [0] * (L + 1)
    ones = 0
    for i, ch in enumerate(s):
        if ch == "1":
            rest = L - i - 1
            for t in range(rest + 1):
                counts[ones + t] = (counts[ones + t] + C[rest][t]) % MOD
            ones += 1
    total = sum(counts[c] for c in range(1, L + 1) if steps[c] <= k - 1)
    if steps[ones] <= k - 1:
        total += 1
    return total % MOD
