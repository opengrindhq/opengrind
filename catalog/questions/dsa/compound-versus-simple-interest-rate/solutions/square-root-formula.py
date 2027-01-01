import math


def find_rate(principal: int, difference: int) -> int:
    # Cut the principal into 10,000 equal parts. The difference is rate * rate of them.
    parts = difference * 10000 // principal
    return math.isqrt(parts)
