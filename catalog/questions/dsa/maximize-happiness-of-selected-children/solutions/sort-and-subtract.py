def maximum_happiness_sum(happiness: list[int], k: int) -> int:
    ranked = sorted(happiness, reverse=True)
    total = 0
    for turn in range(k):
        # The child picked on this turn has lost 1 on each earlier turn, but never goes below 0.
        worth = max(ranked[turn] - turn, 0)
        total += worth
    return total
