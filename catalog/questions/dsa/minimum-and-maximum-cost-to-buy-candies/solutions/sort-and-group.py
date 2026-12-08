def min_max_candy_cost(costs: list[int], k: int) -> list[int]:
    a = sorted(costs)
    n = len(a)
    least = 0
    lo, hi = 0, n - 1
    while lo <= hi:
        # Buy the cheapest left; the k most expensive left are free.
        least += a[lo]
        lo += 1
        hi -= k
    most = 0
    lo, hi = 0, n - 1
    while lo <= hi:
        # Buy the most expensive left; the k cheapest left are free.
        most += a[hi]
        hi -= 1
        lo += k
    return [least, most]
