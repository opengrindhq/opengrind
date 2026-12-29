import math


def min_max_ratio(soldiers: list[int], tanks: int) -> float:
    lo, hi = 0.0, float(max(soldiers))
    for _ in range(100):
        mid = (lo + hi) / 2
        need = sum(math.ceil(s / mid) for s in soldiers)
        if need <= tanks:
            hi = mid
        else:
            lo = mid
    return hi
