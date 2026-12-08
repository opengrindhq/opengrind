from math import isqrt


def min_operations(k: int) -> int:
    best = k - 1  # one element raised to k, with no copies
    for copies in range(1, isqrt(k) + 2):
        value = -(-k // copies)  # rounded up, so copies times value reaches k
        best = min(best, copies + value - 2)
    return best
