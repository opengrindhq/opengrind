from math import comb


def ideal_arrays(n: int, max_value: int) -> int:
    MOD = 10**9 + 7
    gaps = n - 1
    # Each rise at least doubles the value, so k rises need 2^k <= max_value.
    most_rises = min(gaps, max_value.bit_length() - 1)
    # chains[v]: chains with k rises that end at v.
    chains = [1] * (max_value + 1)
    chains[0] = 0
    total = 0
    for k in range(most_rises + 1):
        found = sum(chains)
        placings = comb(gaps, k)
        arrays = found * placings
        total = (total + arrays) % MOD
        nxt = [0] * (max_value + 1)
        for d in range(1, max_value + 1):
            c = chains[d]
            if c:
                # Start at 2d: staying on d is a repeat, not a rise.
                for m in range(2 * d, max_value + 1, d):
                    nxt[m] = grown = nxt[m] + c
        chains = [x % MOD for x in nxt]
    return total
