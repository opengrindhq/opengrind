def maximum_happiness_sum(happiness: list[int], k: int) -> int:
    ranked = sorted(happiness, reverse=True)
    total = 0
    for turn in range(k):
        # The child picked on this turn has lost one point for each earlier turn.
        total += max(ranked[turn] - turn, 0)
    return total
