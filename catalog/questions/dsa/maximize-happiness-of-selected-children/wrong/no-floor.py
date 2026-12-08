def maximum_happiness_sum(happiness: list[int], k: int) -> int:
    # Wrong on purpose: lets a waiting child's happiness go negative.
    ranked = sorted(happiness, reverse=True)
    return sum(ranked[turn] - turn for turn in range(k))
