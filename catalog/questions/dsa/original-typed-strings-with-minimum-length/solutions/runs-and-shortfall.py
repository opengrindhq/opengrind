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

    # The r first letters are always there. A text is short when it has fewer than `need` extra letters.
    need = k - r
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

    # Pretend a run can give any number of extra letters. Going past a run's limit takes `length` extra letters.
    # forced[j] is the ways to push some runs past their limit with j extra letters: taken off for an odd number of runs.
    forced = [1] + [0] * (need - 1)
    for length in runs:
        if length >= need:
            continue
        moved = [0] * length + forced[:need - length]
        forced = [(forced[j] - moved[j]) % MOD for j in range(need)]

    short = 0
    for j in range(need):
        # Up to `spare` extra letters are left to spread over the r runs, with no limit.
        spare = need - 1 - j
        spread = comb(spare + r, r)
        short = (short + forced[j] * spread) % MOD
    return (total - short) % MOD
