def minimize_array_value(nums):
    best = 0
    total = 0
    for i, value in enumerate(nums):
        total += value
        # The first i + 1 values hold this many units between them, so their average, rounded up, is a floor.
        best = max(best, (total + i) // (i + 1))
    return best
