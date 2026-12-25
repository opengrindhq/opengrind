def min_stone_sum(piles: list[int], k: int) -> int:
    # Wrong on purpose: works through the piles in turn, one operation each, instead of choosing the largest.
    sizes = list(piles)
    for t in range(k):
        i = t % len(sizes)
        size = sizes[i]
        removed = size // 2
        kept = size - removed
        sizes[i] = kept
    return sum(sizes)
