from bisect import bisect_left
from itertools import permutations


def min_total_distance(n: int, gates: list[int], fishermen: list[int]) -> int:
    best = None
    for order in permutations(range(3)):
        free = list(range(1, n + 1))
        total = 0
        for i in order:
            g, k = gates[i], fishermen[i]
            hi = bisect_left(free, g)
            lo = hi - 1
            for _ in range(k):
                if lo >= 0 and (hi >= len(free) or g - free[lo] <= free[hi] - g):
                    total += g - free[lo]
                    lo -= 1
                else:
                    total += free[hi] - g
                    hi += 1
            del free[lo + 1:hi]
        if best is None or total < best:
            best = total
    return best
