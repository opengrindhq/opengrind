def max_coins(piles: list[int]) -> int:
    piles.sort()
    n = len(piles) // 3
    total = 0
    for i in range(n, len(piles), 2):
        total += piles[i]
    return total
