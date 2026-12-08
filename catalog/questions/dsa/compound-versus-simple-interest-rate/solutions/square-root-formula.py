import math


def find_rate(principal: int, difference: int) -> int:
    # The gap is principal times rate squared over 10000, so the rate is its square root.
    return math.isqrt(difference * 10000 // principal)
