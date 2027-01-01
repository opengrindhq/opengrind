def count_k_reducible_numbers(s: str, k: int) -> int:
    MOD = 10**9 + 7
    L = len(s)
    budget = k - 1  # a number above 1 spends one step becoming its count of 1 bits
    # steps[c]: steps a count c needs to reach 1 (1 needs none).
    steps = [0] * (L + 1)
    for c in range(2, L + 1):
        after = bin(c).count("1")
        steps[c] = 1 + steps[after]
    # C[i][j]: ways to fill i free places with exactly j ones, modulo MOD (binomial coefficients).
    C = [[0] * (L + 1) for _ in range(L + 1)]
    for i in range(L + 1):
        C[i][0] = 1
        for j in range(1, i + 1):
            C[i][j] = (C[i - 1][j - 1] + C[i - 1][j]) % MOD
    # counts[c]: numbers below n with exactly c ones. Where s has a 1, put a 0 there and let the places after it be free.
    counts = [0] * (L + 1)
    ones = 0  # ones in the digits of s kept so far
    for place, digit in enumerate(s):
        rest = L - place - 1
        if digit == "1":
            for t in range(rest + 1):
                counts[ones + t] = (counts[ones + t] + C[rest][t]) % MOD
            ones += 1
    total = 0
    for row in range(1, L + 1):  # every number with this many ones shares one fate
        if steps[row] <= budget:
            total = (total + counts[row]) % MOD
    return total
