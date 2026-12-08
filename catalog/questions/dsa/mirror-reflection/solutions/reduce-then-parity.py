from math import gcd


def mirror_reflection(p: int, q: int) -> int:
    # Divide out the common factor: the reduced counts are the widths across and up to the first corner.
    common = gcd(p, q)
    across = p // common
    up = q // common
    if across % 2 == 0:
        return 2
    if up % 2 == 0:
        return 0
    return 1
