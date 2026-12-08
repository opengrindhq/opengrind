def num_trees(n: int) -> int:
    # Wrong on purpose: the closed form, with the running product kept in 32-bit signed integers.
    def wrap(x: int) -> int:
        x &= 0xFFFFFFFF
        return x - (1 << 32) if x >= (1 << 31) else x

    binom = 1
    for i in range(n):
        binom = wrap(binom * (2 * n - i)) // (i + 1)
    return binom // (n + 1)
