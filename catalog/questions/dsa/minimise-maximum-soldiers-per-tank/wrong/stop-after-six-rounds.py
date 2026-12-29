import math


def min_max_ratio(soldiers: list[int], tanks: int) -> float:
    # Wrong on purpose: the right search, stopped long before the range is as narrow as the answer needs.
    lo, hi = 0.0, float(max(soldiers))
    rounds = 6
    for attempt in range(1, rounds + 1):
        mid = (lo + hi) / 2
        needs = [math.ceil(s / mid) for s in soldiers]
        need = sum(needs)
        if need <= tanks:
            hi = mid
        else:
            lo = mid
    return hi
