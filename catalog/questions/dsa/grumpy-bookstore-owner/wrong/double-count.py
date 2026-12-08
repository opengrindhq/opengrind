def max_satisfied(customers: list[int], grumpy: list[int], minutes: int) -> int:
    # Wrong on purpose: adds every visitor of the busiest run, including the calm minutes already counted.
    n = len(customers)
    base = sum(c for c, g in zip(customers, grumpy) if g == 0)
    best = max(sum(customers[s:s + minutes]) for s in range(n - minutes + 1))
    return base + best
