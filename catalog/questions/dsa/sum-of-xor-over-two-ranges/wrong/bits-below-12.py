def xor_sum(a: int, b: int, c: int, d: int) -> int:
    MOD = 1_000_000_007

    def ones(n: int, place: int) -> int:
        # How many numbers in 0..n have a 1 in this place. The digit repeats in groups: place zeros, then place ones.
        # Each whole group holds place ones. In the numbers left over, the first place of them are zeros.
        return (n + 1) // (2 * place) * place + max(0, (n + 1) % (2 * place) - place)

    len_a = b - a + 1
    len_c = d - c + 1
    total = 0
    # Wrong on purpose: only bits 0 to 11 are counted, so the 4096s place is missed.
    for bit in range(12):
        place = 1 << bit
        a_ones = ones(b, place) - ones(a - 1, place)
        a_zeros = len_a - a_ones
        c_ones = ones(d, place) - ones(c - 1, place)
        c_zeros = len_c - c_ones
        # A pair differs here when one number has a 1 and the other has a 0.
        differ = a_ones * c_zeros + a_zeros * c_ones
        added = differ * place
        total += added
    return total % MOD
