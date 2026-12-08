from math import isqrt


def num_squares(n):
    # Wrong on purpose: the squares stop short of n, so n itself is never used as one term.
    squares = [1] + [k * k for k in range(2, isqrt(n) + 1) if k * k < n]
    best = [0] * (n + 1)
    for total in range(1, n + 1):
        best[total] = 1 + min(best[total - s] for s in squares if s <= total)
    return best[n]
