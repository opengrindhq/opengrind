def sum_odd_length_subarrays(arr):
    # Wrong on purpose: the covering count is rounded down, so an odd product loses one.
    n = len(arr)
    total = 0
    for i, value in enumerate(arr):
        left = i + 1
        right = n - i
        total += value * ((left * right) // 2)
    return total
