def min_non_zero_product(p: int) -> int:
    # Wrong on purpose: the running products are kept in a 32-bit signed int, as Java or C++ code written with int would
    # keep them, so they wrap around once they pass 2^31.
    def int32(x: int) -> int:
        return (x + 2**31) % 2**32 - 2**31

    MOD = 10**9 + 7
    largest = (1 << p) - 1
    base, result = (largest - 1) % MOD, 1
    e = (1 << (p - 1)) - 1
    while e > 0:
        if e & 1:
            result = int32(result * base) % MOD
        base = int32(base * base) % MOD
        e >>= 1
    return int32(largest % MOD * result) % MOD
