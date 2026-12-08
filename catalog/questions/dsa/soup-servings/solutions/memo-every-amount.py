import sys
from functools import lru_cache


def soup_servings(n: int) -> float:
    units = -(-n // 25)  # the volume in units of 25 ml, rounded up
    sys.setrecursionlimit(1_000_000)

    @lru_cache(maxsize=None)
    def prob(a: int, b: int) -> float:
        if a <= 0 and b <= 0:
            return 0.5  # both empty at the same time: half a win for A
        if a <= 0:
            return 1.0
        if b <= 0:
            return 0.0
        return 0.25 * (prob(a - 4, b) + prob(a - 3, b - 1) + prob(a - 2, b - 2) + prob(a - 1, b - 3))

    return prob(units, units)
