def min_max_candy_cost(costs: list[int], k: int) -> list[int]:
    # Wrong on purpose: stops once fewer than k plus one candies are left, so the leftovers are never counted.
    a = sorted(costs)
    n = len(a)
    least = 0
    lo, hi = 0, n - 1
    while hi - lo + 1 >= k + 1:
        least += a[lo]
        lo += 1
        hi -= k
    most = 0
    lo, hi = 0, n - 1
    while hi - lo + 1 >= k + 1:
        most += a[hi]
        hi -= 1
        lo += k
    return [least, most]
