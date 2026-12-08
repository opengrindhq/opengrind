from math import gcd


def mirror_reflection(p: int, q: int) -> int:
    # Wrong on purpose: the even count up, which means receptor 0, is never checked.
    across = p // gcd(p, q)
    if across % 2 == 0:
        return 2
    return 1
