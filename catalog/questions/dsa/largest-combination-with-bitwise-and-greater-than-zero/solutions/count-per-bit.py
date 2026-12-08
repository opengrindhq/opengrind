def largest_combination(candidates: list[int]) -> int:
    best = 0
    # Every value is at most 10^7, which needs bits 0 to 23.
    for bit in range(24):
        count = 0
        for x in candidates:
            if (x >> bit) & 1:
                count += 1
        best = max(best, count)
    return best
