from math import isqrt


def num_squares(n):
    # Wrong on purpose: always take the largest square that fits, and never reconsider.
    count = 0
    while n > 0:
        n -= isqrt(n) ** 2
        count += 1
    return count
