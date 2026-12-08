def xor_sum(a: int, b: int, c: int, d: int) -> int:
    MOD = 1_000_000_007

    def ones(n: int, bit: int) -> int:
        # How many values in 0..n have this bit set.
        period = 1 << (bit + 1)
        half = 1 << bit
        full, rem = divmod(n + 1, period)
        return full * half + max(0, rem - half)

    len_a = b - a + 1
    len_c = d - c + 1
    total = 0
    # 5000 < 8192, so bits 0 to 12 are enough.
    for bit in range(13):
        a_ones = ones(b, bit) - ones(a - 1, bit)
        c_ones = ones(d, bit) - ones(c - 1, bit)
        differ = a_ones * (len_c - c_ones) + (len_a - a_ones) * c_ones
        total += differ << bit
    return total % MOD
