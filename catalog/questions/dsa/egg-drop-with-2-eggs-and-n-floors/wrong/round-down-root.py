import math


def two_egg_drop(n: int) -> int:
    # Wrong on purpose: inverts the triangle sum and rounds down instead of up.
    return (math.isqrt(8 * n + 1) - 1) // 2
