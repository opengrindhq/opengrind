from math import isqrt


def num_squares(n):
    squares = [k * k for k in range(1, isqrt(n) + 1)]
    best = [0] * (n + 1)
    for total in range(1, n + 1):
        best[total] = 1 + min(best[total - s] for s in squares if s <= total)
    return best[n]
