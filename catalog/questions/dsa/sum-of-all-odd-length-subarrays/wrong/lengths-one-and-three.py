def sum_odd_length_subarrays(arr):
    # Wrong on purpose: only windows of length one and three are added.
    total = 0
    for start in range(len(arr)):
        for length in (1, 3):
            end = start + length
            if end <= len(arr):
                total += sum(arr[start:end])
    return total
