from bisect import bisect_left


def min_total_distance(n: int, gates: list[int], fishermen: list[int]) -> int:
    # Wrong on purpose: opens the gates in the order they were given and never tries another order.
    free = list(range(1, n + 1))
    total = 0
    for i in range(3):
        g = gates[i]
        start = bisect_left(free, g)
        lo, hi = start - 1, start
        for _ in range(fishermen[i]):
            left = g - free[lo] if lo >= 0 else n
            right = free[hi] - g if hi < len(free) else n
            if left <= right:
                spot = free[lo]
                total += left
                lo -= 1
            else:
                spot = free[hi]
                total += right
                hi += 1
        del free[lo + 1:hi]
    return total
