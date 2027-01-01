def count_greater(counts: list[int], k: int) -> int:
    # Wrong on purpose: counts elements equal to k as well.
    total = 0
    for c in counts:
        if c >= k:
            total += 1
    return total
