def min_max_candy_cost(costs: list[int], k: int) -> list[int]:
    # Wrong on purpose: stops once fewer than k plus one candies are left, so the last purchase is never paid for.
    a = sorted(costs)
    n = len(a)
    least = 0
    lo, hi = 0, n - 1
    while hi - lo + 1 >= k + 1:
        paid = a[lo]
        least += paid
        lo += 1
        hi -= k
    most = 0
    lo, hi = 0, n - 1
    while hi - lo + 1 >= k + 1:
        paid = a[hi]
        most += paid
        hi -= 1
        lo += k
    return [least, most]
