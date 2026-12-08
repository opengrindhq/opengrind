def min_stone_sum(piles: list[int], k: int) -> int:
    # Wrong on purpose: works through the piles in turn, one operation each, instead of choosing the largest.
    piles = list(piles)
    for t in range(k):
        i = t % len(piles)
        piles[i] -= piles[i] // 2
    return sum(piles)
