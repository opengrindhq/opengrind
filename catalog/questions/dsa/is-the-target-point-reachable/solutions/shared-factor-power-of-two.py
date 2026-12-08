from math import gcd


def is_reachable(target_x: int, target_y: int) -> bool:
    shared = gcd(target_x, target_y)
    return (shared & (shared - 1)) == 0
