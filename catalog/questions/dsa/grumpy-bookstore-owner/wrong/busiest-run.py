def max_satisfied(customers: list[int], grumpy: list[int], minutes: int) -> int:
    # Wrong on purpose: picks the run with the most visitors, whatever the grumpy minutes say.
    n = len(customers)
    base = sum(c for c, g in zip(customers, grumpy) if g == 0)
    busiest, gain = -1, 0
    for start in range(n - minutes + 1):
        end = start + minutes - 1
        crowd = sum(customers[start:end + 1])
        unhappy = sum(customers[i] for i in range(start, end + 1) if grumpy[i])
        if crowd > busiest:
            busiest, gain = crowd, unhappy
    return base + gain
