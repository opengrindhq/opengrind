def minimize_array_value(nums):
    low, high = 0, max(nums)
    while low < high:
        mid = (low + high) // 2
        total = 0
        fits = True
        for size, value in enumerate(nums, 1):
            total += value
            room = mid * size  # the most the first `size` values may hold between them
            if total > room:
                fits = False
                break
        if fits:
            high = mid  # mid fits, so every higher target does too; mid may still be the lowest
        else:
            low = mid + 1  # mid is too low, so every lower target is too
    return low
