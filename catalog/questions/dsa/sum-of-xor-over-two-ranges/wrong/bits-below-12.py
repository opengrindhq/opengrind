def xor_sum(a: int, b: int, c: int, d: int) -> int:
    # Wrong on purpose: only bits 0 to 11 are counted, so bit 12 (4096) is missed.
    MOD = 1_000_000_007

    def ones(n: int, bit: int) -> int:
        period = 1 << (bit + 1)
        half = 1 << bit
        full, rem = divmod(n + 1, period)
        return full * half + max(0, rem - half)

    len_a = b - a + 1
    len_c = d - c + 1
    total = 0
    for bit in range(12):
        a_ones = ones(b, bit) - ones(a - 1, bit)
        c_ones = ones(d, bit) - ones(c - 1, bit)
        differ = a_ones * (len_c - c_ones) + (len_a - a_ones) * c_ones
        total += differ << bit
    return total % MOD
