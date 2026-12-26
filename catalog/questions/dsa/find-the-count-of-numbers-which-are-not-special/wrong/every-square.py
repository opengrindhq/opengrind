import math


def non_special_count(l: int, r: int) -> int:
    # Wrong on purpose: counts every perfect square as special, including squares of numbers that are not prime.
    squares = math.isqrt(r) - math.isqrt(l - 1)
    return (r - l + 1) - squares
