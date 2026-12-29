from bisect import bisect_left
from itertools import permutations


def min_total_distance(n: int, gates: list[int], fishermen: list[int]) -> int:
    best = None
    for order in permutations(range(3)):
        free = list(range(1, n + 1))
        taken = {}
        for i in order:
            g = gates[i]
            hi = bisect_left(free, g)
            lo = hi - 1
            for _ in range(fishermen[i]):
                # The nearer of the two wins. A tie, or nothing left above, goes to the lower spot.
                if lo >= 0 and (hi >= len(free) or g - free[lo] <= free[hi] - g):
                    lo -= 1
                else:
                    hi += 1
            # The group filled one unbroken stretch of the free list.
            taken[i] = free[lo + 1:hi]
            del free[lo + 1:hi]
        total = sum(abs(spot - gates[i]) for i in range(3) for spot in taken[i])
        if best is None or total < best:
            best = total
    return best
