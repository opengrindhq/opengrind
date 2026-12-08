from bisect import bisect_left


def min_total_distance(n: int, gates: list[int], fishermen: list[int]) -> int:
    # Wrong on purpose: opens the gates in the order they were given and never tries another order.
    free = list(range(1, n + 1))
    total = 0
    for g, k in zip(gates, fishermen):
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
    return total
