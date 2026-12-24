def max_satisfied(customers: list[int], grumpy: list[int], minutes: int) -> int:
    n = len(customers)
    best = 0
    for start in range(n - minutes + 1):
        # The run covers minutes start to start + minutes - 1. Score the whole day with it.
        total = 0
        for i in range(n):
            if grumpy[i] == 0 or start <= i < start + minutes:
                total += customers[i]
        best = max(best, total)
    return best
