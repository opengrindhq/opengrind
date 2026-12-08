def min_unhappiness(happiness: list[int]) -> int:
    total = 0
    for slot, value in enumerate(sorted(happiness), start=1):
        total += abs(value - slot)
    return total
