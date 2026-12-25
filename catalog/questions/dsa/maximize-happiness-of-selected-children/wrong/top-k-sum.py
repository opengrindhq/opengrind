def maximum_happiness_sum(happiness: list[int], k: int) -> int:
    # Wrong on purpose: ignores the points children lose while they wait.
    return sum(sorted(happiness, reverse=True)[:k])
