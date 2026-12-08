import math
from fractions import Fraction


def min_skips(dist, speed, hours_before):
    n = len(dist)
    # Try skipping the first k rests, for k = 0, 1, 2, ...
    for skipped in range(n):
        clock = Fraction(0)
        for i, d in enumerate(dist):
            clock += Fraction(d, speed)
            if i < n - 1 and i >= skipped:
                clock = Fraction(math.ceil(clock))
        if clock <= hours_before:
            return skipped
    return -1
