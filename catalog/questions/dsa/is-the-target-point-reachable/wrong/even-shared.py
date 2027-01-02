from math import gcd


def is_reachable(target_x: int, target_y: int) -> bool:
    # Wrong on purpose: accepts a shared factor of 1, or any even one.
    shared = gcd(target_x, target_y)
    return shared == 1 or shared % 2 == 0
