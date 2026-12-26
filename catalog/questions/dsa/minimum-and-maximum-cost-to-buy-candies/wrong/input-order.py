def min_max_candy_cost(costs: list[int], k: int) -> list[int]:
    # Wrong on purpose: the order of the input decides which candies are paid for, with no sorting.
    a = costs
    n = len(a)
    least = 0
    lo, hi = 0, n - 1
    while lo <= hi:
        paid = a[lo]
        least += paid
        lo += 1
        hi -= k
    most = 0
    lo, hi = 0, n - 1
    while lo <= hi:
        paid = a[hi]
        most += paid
        hi -= 1
        lo += k
    return [least, most]
