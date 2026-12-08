def minimize_array_value(nums):
    best = 0
    total = 0
    for i, value in enumerate(nums):
        total += value
        best = max(best, total // (i + 1))
    return best
