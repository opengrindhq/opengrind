import math


def is_power_of_three(n):
    # Wrong on purpose: the logarithm of a power of three is not always an exact whole number in floating point.
    if n <= 0:
        return False
    x = math.log(n, 3)
    return x == round(x)
