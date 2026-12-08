def sum_odd_length_subarrays(arr):
    n = len(arr)
    total = 0
    for i, value in enumerate(arr):
        left = i + 1
        right = n - i
        total += value * ((left * right + 1) // 2)
    return total
