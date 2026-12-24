def max_satisfied(customers: list[int], grumpy: list[int], minutes: int) -> int:
    # Visitors of calm minutes are happy whichever run is picked.
    base = sum(c for c, g in zip(customers, grumpy) if g == 0)
    gain = best = 0
    for i in range(len(customers)):
        # The run now ends at minute i, so minute `old` drops out of it.
        old = i - minutes
        enters = customers[i] if grumpy[i] else 0
        leaves = customers[old] if old >= 0 and grumpy[old] else 0
        gain += enters - leaves
        if i >= minutes - 1:
            best = max(best, gain)
    return base + best
