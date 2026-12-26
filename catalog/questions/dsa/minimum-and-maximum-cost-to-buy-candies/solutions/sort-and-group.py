def min_max_candy_cost(costs: list[int], k: int) -> list[int]:
    a = sorted(costs)
    n = len(a)
    least = 0
    lo, hi = 0, n - 1
    while lo <= hi:
        # Pay for the cheapest left; the k most expensive left are free.
        paid = a[lo]
        least += paid
        lo += 1
        hi -= k
    most = 0
    lo, hi = 0, n - 1
    while lo <= hi:
        # Pay for the most expensive left; the k cheapest left are free.
        paid = a[hi]
        most += paid
        hi -= 1
        lo += k
    return [least, most]
