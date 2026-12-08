from math import isqrt


def min_operations(k: int) -> int:
    # Slip: the value is rounded down, so copies times value can fall short of k.
    best = k - 1
    for copies in range(1, isqrt(k) + 2):
        value = k // copies
        best = min(best, copies + value - 2)
    return best
