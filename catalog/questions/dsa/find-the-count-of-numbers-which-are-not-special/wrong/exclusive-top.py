import math


def non_special_count(l: int, r: int) -> int:
    # Wrong on purpose: the top of the range is treated as exclusive, so a special number equal to r is missed.
    special = 0
    p = 2
    while p * p < r:
        if all(p % d for d in range(2, math.isqrt(p) + 1)) and p * p >= l:
            special += 1
        p += 1
    return (r - l + 1) - special
