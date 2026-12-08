def sum_odd_length_subarrays(arr):
    total = 0
    n = len(arr)
    for start in range(n):
        for end in range(start, n):
            if (end - start) % 2 == 0:
                total += sum(arr[start:end + 1])
    return total
