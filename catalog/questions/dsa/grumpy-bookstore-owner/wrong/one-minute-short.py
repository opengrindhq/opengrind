def max_satisfied(customers: list[int], grumpy: list[int], minutes: int) -> int:
    # Wrong on purpose: the run is one minute shorter than the technique lasts.
    n = len(customers)
    base = sum(c for c, g in zip(customers, grumpy) if g == 0)
    k = minutes - 1
    best = 0
    for start in range(n - k + 1):
        best = max(best, sum(customers[i] for i in range(start, start + k) if grumpy[i]))
    return base + best
