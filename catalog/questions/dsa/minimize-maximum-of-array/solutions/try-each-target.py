def minimize_array_value(nums):
    target = 0
    while True:
        total = 0
        fits = True
        for i, value in enumerate(nums):
            total += value
            if total > target * (i + 1):
                fits = False
                break
        if fits:
            return target
        target += 1
