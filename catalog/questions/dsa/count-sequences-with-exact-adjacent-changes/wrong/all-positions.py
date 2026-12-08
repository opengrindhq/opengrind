from math import comb

MOD = 998244353


def count_sequences(length: int, values: int, changes: int) -> int:
    # Wrong on purpose: chooses the changed positions from all length positions, counting the first element.
    return comb(length, changes) * values * pow(values - 1, changes, MOD) % MOD
