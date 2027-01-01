def count_greater(counts: list[int], k: int) -> int:
    ordered = sorted(counts)
    total = 0
    for i in range(len(ordered) - 1, -1, -1):
        c = ordered[i]
        if c <= k:
            break
        total += 1
    return total
