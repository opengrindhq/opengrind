from math import gcd


def can_measure_water(x: int, y: int, target: int) -> bool:
    # Wrong on purpose: checks the common factor but never checks the total the jugs can hold.
    return target % gcd(x, y) == 0
