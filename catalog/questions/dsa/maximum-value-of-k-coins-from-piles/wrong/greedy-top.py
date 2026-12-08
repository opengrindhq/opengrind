def max_value_of_coins(piles: list[list[int]], k: int) -> int:
    # Wrong on purpose: k times, take the largest coin showing on top of any stack.
    taken = [0] * len(piles)
    total = 0
    for _ in range(k):
        best = None
        for i, pile in enumerate(piles):
            if taken[i] < len(pile) and (best is None or pile[taken[i]] > piles[best][taken[best]]):
                best = i
        total += piles[best][taken[best]]
        taken[best] += 1
    return total
