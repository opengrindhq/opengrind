import math


def two_egg_drop(n: int) -> int:
    # Wrong on purpose: moves the first egg up in equal gaps of about the square root of n.
    gap = math.isqrt(n)
    floor = 0
    used = 0
    worst = 0
    while floor < n:
        below = min(gap, n - floor) - 1  # floors the last egg must climb if this drop breaks
        floor += below + 1
        used += 1
        total = used + below
        worst = max(worst, total)
    return worst
