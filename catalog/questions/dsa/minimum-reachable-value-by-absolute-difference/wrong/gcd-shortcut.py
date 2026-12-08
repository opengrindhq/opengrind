import math


def min_reachable(a: int, b: int) -> int:
    # Wrong on purpose: assumes the answer is always the greatest common divisor.
    return math.gcd(a, abs(b))
