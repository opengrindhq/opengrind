def min_absorbed_energy(first: list[int], second: list[int]) -> int:
    # Wrong on purpose: each first-list value takes the closest free second-list value, in the given order.
    free = sorted(second)
    total = 0
    for x in first:
        best_i = min(range(len(free)), key=lambda i: abs(free[i] - x))
        total += abs(free[best_i] - x)
        free.pop(best_i)
    return total
