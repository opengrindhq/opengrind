def k_concatenation_max_sum(arr: list[int], k: int) -> int:
    values = arr * k
    best = 0
    for start in range(len(values)):
        total = 0
        for end in range(start, len(values)):
            total += values[end]
            best = max(best, total)
    return best % (10**9 + 7)
