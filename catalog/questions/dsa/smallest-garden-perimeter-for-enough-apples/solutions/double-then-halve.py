def minimum_perimeter(needed_apples):
    low, high = 1, 1
    apples = 12  # what a plot of half-width 1 holds
    while apples < needed_apples:
        low, high = high + 1, 2 * high  # high is too small, so the answer is above it
        apples = 2 * high * (high + 1) * (2 * high + 1)
    while low < high:
        mid = (low + high) // 2
        held = 2 * mid * (mid + 1) * (2 * mid + 1)
        if held >= needed_apples:
            high = mid  # mid is enough, and it may be the smallest
        else:
            low = mid + 1
    return 8 * low
