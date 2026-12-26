def k_concatenation_max_sum(arr: list[int], k: int) -> int:
    values = arr * k
    best = 0  # the empty block
    for start in range(len(values)):
        total = 0
        from_here = 0  # largest sum of a block from this start, the empty block included
        for end in range(start, len(values)):
            total += values[end]
            from_here = max(from_here, total)
        best = max(best, from_here)
    return best % (10**9 + 7)
