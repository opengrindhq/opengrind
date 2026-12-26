def sum_odd_length_subarrays(arr):
    n = len(arr)
    total = 0
    for start in range(n):
        for end in range(start, n):
            length = end - start + 1
            if length % 2 == 1:
                window = 0
                for i in range(start, end + 1):
                    window += arr[i]
                total += window
    return total
