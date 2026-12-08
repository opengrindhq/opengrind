from math import comb


def count_great_arrays(n: int, m: int, k: int) -> int:
    # Wrong on purpose: every value is assumed to have as many partners as the all-ones value.
    mod = 1_000_000_007
    return pow(2, m, mod) * pow(comb(m, k), n - 1, mod) % mod
