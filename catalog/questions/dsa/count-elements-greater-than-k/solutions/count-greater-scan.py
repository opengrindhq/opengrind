def count_greater(counts: list[int], k: int) -> int:
    total = 0
    for c in counts:
        if c > k:
            total += 1
    return total
