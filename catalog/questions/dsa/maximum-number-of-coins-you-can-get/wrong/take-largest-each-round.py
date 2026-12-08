def max_coins(piles: list[int]) -> int:
    piles.sort()
    total = 0
    n = len(piles) // 3
    for i in range(n + 1, len(piles), 2):
        total += piles[i]
    return total
