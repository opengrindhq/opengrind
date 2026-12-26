import math


def count_derangements(n: int) -> int:
    # Wrong on purpose: the nearest whole number to n! / e is the count, but its remainder modulo
    # 10^9 + 7 is never taken.
    return round(math.factorial(n) / math.e)
