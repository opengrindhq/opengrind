from math import comb


def ideal_arrays(n: int, max_value: int) -> int:
    MOD = 10**9 + 7
    # chains[v]: rising divisor chains of the current length that end at v.
    chains = [1] * (max_value + 1)
    chains[0] = 0
    total = 0
    # A chain of k + 1 values needs 2^k <= max_value, so only a few lengths are possible.
    for k in range(min(n - 1, max_value.bit_length() - 1) + 1):
        total = (total + comb(n - 1, k) * sum(chains)) % MOD
        nxt = [0] * (max_value + 1)
        for d in range(1, max_value + 1):
            c = chains[d]
            if c:
                for m in range(2 * d, max_value + 1, d):
                    nxt[m] += c
        chains = [x % MOD for x in nxt]
    return total
