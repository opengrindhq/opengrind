def min_max_candy_cost(costs: list[int], k: int) -> list[int]:
    # Wrong on purpose: the order of the input decides which candies are bought, with no sorting.
    a = costs
    n = len(a)
    least = 0
    lo, hi = 0, n - 1
    while lo <= hi:
        least += a[lo]
        lo += 1
        hi -= k
    most = 0
    lo, hi = 0, n - 1
    while lo <= hi:
        most += a[hi]
        hi -= 1
        lo += k
    return [least, most]
