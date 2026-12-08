def the_maximum_achievable_x(num, t):
    # Wrong on purpose: assumes num may never go past 50, the top of the input range.
    return num + 2 * min(t, 50 - num)
