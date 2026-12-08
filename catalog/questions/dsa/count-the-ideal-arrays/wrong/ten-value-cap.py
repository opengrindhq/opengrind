from math import comb


def ideal_arrays(n: int, max_value: int) -> int:
    # Wrong on purpose: assumes an ideal array never uses more than ten different values.
    MOD = 10**9 + 7
    chains = [1] * (max_value + 1)
    chains[0] = 0
    total = 0
    for k in range(min(n - 1, 9) + 1):
        total = (total + comb(n - 1, k) * sum(chains)) % MOD
        nxt = [0] * (max_value + 1)
        for d in range(1, max_value + 1):
            c = chains[d]
            if c:
                for m in range(2 * d, max_value + 1, d):
                    nxt[m] += c
        chains = [x % MOD for x in nxt]
    return total
