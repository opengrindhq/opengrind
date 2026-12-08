import math


def bulb_switch(n):
    # A bulb ends on only when its divisors pair up with one left over, which happens for perfect squares.
    return math.isqrt(n)
