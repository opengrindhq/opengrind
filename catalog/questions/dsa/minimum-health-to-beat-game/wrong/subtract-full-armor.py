def min_health(damage: list[int], armor: int) -> int:
    # Wrong on purpose: subtracts the whole armor, even when it is more than the hit it lands on.
    return max(1, sum(damage) - armor + 1)
