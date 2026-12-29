def min_unhappiness(happiness: list[int]) -> int:
    # Wrong on purpose: each guest, in input order, takes the nearest free slot.
    n = len(happiness)
    free = [True] * (n + 1)
    total = 0
    for value in happiness:
        best = None
        for slot in range(1, n + 1):
            if free[slot] and (best is None or abs(value - slot) < abs(value - best)):
                best = slot
        free[best] = False
        gap = abs(value - best)
        total += gap
    return total
