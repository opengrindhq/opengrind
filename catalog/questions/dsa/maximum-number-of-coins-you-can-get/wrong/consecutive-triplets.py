def max_coins(piles: list[int]) -> int:
    piles.sort()
    total = 0
    for i in range(1, len(piles), 3):
        total += piles[i]
    return total
