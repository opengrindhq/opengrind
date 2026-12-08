def count_greater(counts: list[int], k: int) -> int:
    # Wrong on purpose: counts elements equal to k as well.
    return sum(1 for c in counts if c >= k)
