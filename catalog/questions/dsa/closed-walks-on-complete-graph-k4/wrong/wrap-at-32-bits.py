def count_closed_walks(n: int) -> int:
    # Wrong on purpose: counts kept in 32 bits, so they wrap around once they pass 2^32.
    MOD = 1000000007
    at_o, at_other = 1, 0
    for _ in range(n):
        at_o, at_other = (3 * at_other) % 2**32, (at_o + 2 * at_other) % 2**32
    return at_o % MOD
