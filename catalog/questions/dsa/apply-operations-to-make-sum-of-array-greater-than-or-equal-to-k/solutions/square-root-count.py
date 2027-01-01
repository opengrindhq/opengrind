from math import isqrt


def min_operations(k: int) -> int:
    best = k - 1  # one element raised to k, with no copies
    limit = isqrt(k) + 1
    for count in range(1, limit + 1):
        value = -(-k // count)  # rounded up, so count times value reaches k
        adds = value - 1
        copies = count - 1
        cost = adds + copies
        best = min(best, cost)
    return best
