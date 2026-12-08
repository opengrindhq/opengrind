def pick_gifts(gifts: list[int], k: int) -> int:
    piles = list(gifts)
    for _ in range(k):
        biggest = max(range(len(piles)), key=lambda i: piles[i])
        piles[biggest] = int(piles[biggest] ** 0.5)
    return sum(piles)
