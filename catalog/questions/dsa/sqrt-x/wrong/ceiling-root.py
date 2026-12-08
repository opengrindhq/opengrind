def my_sqrt(x):
    # Wrong on purpose: finds the smallest root whose square reaches x, which rounds up.
    low, high = 0, x
    while low < high:
        mid = (low + high) // 2
        if mid * mid < x:
            low = mid + 1
        else:
            high = mid
    return low
