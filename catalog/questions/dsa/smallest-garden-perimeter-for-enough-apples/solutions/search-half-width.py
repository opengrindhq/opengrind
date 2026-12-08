def minimum_perimeter(needed_apples):
    # A plot with half-width r has side 2r and holds 2r(r+1)(2r+1) apples.
    low, high = 1, 100000
    while low < high:
        mid = (low + high) // 2
        if 2 * mid * (mid + 1) * (2 * mid + 1) >= needed_apples:
            high = mid
        else:
            low = mid + 1
    return 8 * low
