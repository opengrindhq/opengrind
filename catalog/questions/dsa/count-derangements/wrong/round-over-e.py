import math


def count_derangements(n: int) -> int:
    # Wrong on purpose: the nearest whole number to n! / e is the count, but it is never reduced modulo 10^9 + 7.
    return round(math.factorial(n) / math.e)
