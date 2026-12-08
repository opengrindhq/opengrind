def largest_combination(candidates: list[int]) -> int:
    # Try every non-empty group of entries, and keep the largest one whose AND is above 0.
    n = len(candidates)
    best = 0
    for mask in range(1, 1 << n):
        acc = -1
        size = 0
        for i in range(n):
            if mask >> i & 1:
                acc &= candidates[i]
                size += 1
        if acc > 0 and size > best:
            best = size
    return best
