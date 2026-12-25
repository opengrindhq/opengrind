def max_coins(piles: list[int]) -> int:
    piles.sort()
    total = 0
    for i in range(1, len(piles), 3):
        third = piles[i - 1]  # goes to the third participant
        yours = piles[i]
        first = piles[i + 1]  # goes to the first participant
        total += yours
    return total
