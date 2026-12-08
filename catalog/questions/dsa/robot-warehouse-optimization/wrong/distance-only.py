def min_pickup_cost(packages: list[int]) -> int:
    # Wrong on purpose: counts only the bay number and forgets the 1 charged per unit.
    return sum((i + 1) * p for i, p in enumerate(packages))
