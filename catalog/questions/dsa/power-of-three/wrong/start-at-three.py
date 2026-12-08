def is_power_of_three(n):
    # Wrong on purpose: the search starts at three, so one is never tried.
    p = 3
    while p < n:
        p *= 3
    return p == n
