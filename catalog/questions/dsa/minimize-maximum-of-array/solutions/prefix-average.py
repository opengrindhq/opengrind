def minimize_array_value(nums):
    best = 0
    total = 0
    for size, value in enumerate(nums, 1):
        total += value
        # The first `size` values keep this many units between them, so one must reach their average, rounded up.
        needed = (total + size - 1) // size
        best = max(best, needed)
    return best
