def max_satisfied(customers: list[int], grumpy: list[int], minutes: int) -> int:
    # Wrong on purpose: picks the run with the most visitors, whatever the grumpy minutes say.
    n = len(customers)
    base = sum(c for c, g in zip(customers, grumpy) if g == 0)
    start = max(range(n - minutes + 1), key=lambda s: sum(customers[s:s + minutes]))
    gain = sum(customers[i] for i in range(start, start + minutes) if grumpy[i])
    return base + gain
