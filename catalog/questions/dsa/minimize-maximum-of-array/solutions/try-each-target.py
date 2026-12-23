def minimize_array_value(nums):
    target = 0
    while True:
        total = 0
        fits = True
        for size, value in enumerate(nums, 1):
            total += value
            room = target * size  # the most the first `size` values may hold between them
            if total > room:
                fits = False
                break
        if fits:
            return target
        target += 1
