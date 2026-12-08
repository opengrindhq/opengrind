from math import isqrt


def num_squares(n):
    if n == 0:
        return 0
    # Start from each square and solve the rest again from scratch, with no memory of earlier answers.
    return min(1 + num_squares(n - k * k) for k in range(isqrt(n), 0, -1))
