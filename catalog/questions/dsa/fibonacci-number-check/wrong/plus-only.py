import math


def is_fibonacci(n: int) -> bool:
    # Wrong on purpose: only the plus-four case is checked.
    x = 5 * n * n + 4
    r = math.isqrt(x)
    return r * r == x
