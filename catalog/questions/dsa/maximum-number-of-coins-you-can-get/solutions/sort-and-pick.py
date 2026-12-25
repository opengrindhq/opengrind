def max_coins(piles: list[int]) -> int:
    piles.sort()
    n = len(piles) // 3
    total = 0
    # The n smallest piles go to the third participant.
    for i in range(n, len(piles), 2):
        yours = piles[i]  # the next pile up goes to the first participant
        total += yours
    return total
