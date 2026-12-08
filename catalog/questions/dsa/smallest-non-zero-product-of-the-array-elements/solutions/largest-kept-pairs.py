def min_non_zero_product(p: int) -> int:
    MOD = 10**9 + 7
    largest = (1 << p) - 1
    # The largest value stays. Each other value pairs with the value whose digits are opposite to it, and the two
    # add up to the largest value. A pair with a fixed sum has the smallest product when it is most lopsided,
    # which is largest - 1 and 1. There are 2^(p-1) - 1 such pairs.
    pairs = (1 << (p - 1)) - 1
    return largest % MOD * pow(largest - 1, pairs, MOD) % MOD
