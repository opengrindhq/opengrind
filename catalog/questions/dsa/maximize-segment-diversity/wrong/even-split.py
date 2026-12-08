def max_diversity(values: list[int], k: int) -> int:
    # Wrong on purpose: cut into parts of equal length, ignoring where the repeats are.
    n = len(values)
    total = 0
    start = 0
    for part in range(k):
        size = n // k + (1 if part < n % k else 0)
        total += len(set(values[start:start + size]))
        start += size
    return total
