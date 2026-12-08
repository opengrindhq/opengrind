import math


def is_square(x: int) -> bool:
    if x < 0:
        return False
    r = math.isqrt(x)
    return r * r == x


def is_fibonacci(n: int) -> bool:
    return is_square(5 * n * n + 4) or is_square(5 * n * n - 4)
