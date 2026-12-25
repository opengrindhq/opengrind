def pick_gifts(gifts: list[int], k: int) -> int:
    piles = list(gifts)
    for second in range(k):
        pick = 0
        for i in range(1, len(piles)):
            if piles[i] > piles[pick]:  # a tie keeps the earlier pile; either gives the same total
                pick = i
        before = piles[pick]
        after = int(before ** 0.5)
        piles[pick] = after
    total = sum(piles)
    return total
