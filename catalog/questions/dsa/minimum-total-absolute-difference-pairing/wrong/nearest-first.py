def min_absorbed_energy(first: list[int], second: list[int]) -> int:
    # Wrong on purpose: each value of first takes the nearest partner still free, in the given order.
    free = sorted(second)
    total = 0
    for x in first:
        best_i = min(range(len(free)), key=lambda i: abs(free[i] - x))
        partner = free[best_i]
        cost = abs(partner - x)
        total += cost
        free.pop(best_i)
    return total
