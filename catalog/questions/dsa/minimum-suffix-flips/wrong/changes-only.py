def min_flips(target: str) -> int:
    # Wrong on purpose: counts neighbour changes and forgets the zeros before the first bit.
    return sum(1 for i in range(1, len(target)) if target[i] != target[i - 1])
