from math import gcd


def is_reachable(target_x: int, target_y: int) -> bool:
    # Wrong on purpose: accepts only coordinates with no shared factor.
    return gcd(target_x, target_y) == 1
