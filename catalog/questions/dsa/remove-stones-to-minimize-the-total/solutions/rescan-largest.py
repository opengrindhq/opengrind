def min_stone_sum(piles: list[int], k: int) -> int:
    piles = list(piles)
    for _ in range(k):
        i = max(range(len(piles)), key=piles.__getitem__)
        piles[i] -= piles[i] // 2
    return sum(piles)
