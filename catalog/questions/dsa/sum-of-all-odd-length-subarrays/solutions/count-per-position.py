def sum_odd_length_subarrays(arr):
    n = len(arr)
    total = 0
    for i, value in enumerate(arr):
        starts = i + 1
        ends = n - i
        pairs = starts * ends
        count = (pairs + 1) // 2
        share = value * count
        total += share
    return total
