def max_satisfied(customers: list[int], grumpy: list[int], minutes: int) -> int:
    base = sum(c for c, g in zip(customers, grumpy) if g == 0)
    gain = best = 0
    for i, c in enumerate(customers):
        # The run now ends at minute i: take in minute i, and let minute i - minutes leave.
        if grumpy[i]:
            gain += c
        if i >= minutes and grumpy[i - minutes]:
            gain -= customers[i - minutes]
        if i >= minutes - 1:
            best = max(best, gain)
    return base + best
