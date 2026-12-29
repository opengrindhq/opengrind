def min_unhappiness(happiness: list[int]) -> int:
    values = sorted(happiness)
    total = 0
    for slot, value in enumerate(values, start=1):
        gap = abs(value - slot)
        total += gap
    return total
