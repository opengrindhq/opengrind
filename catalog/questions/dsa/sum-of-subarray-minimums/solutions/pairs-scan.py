def sum_subarray_mins(arr: list[int]) -> int:
    total = 0
    n = len(arr)
    for start in range(n):
        lowest = arr[start]
        for end in range(start, n):
            lowest = min(lowest, arr[end])
            total += lowest
    return total % (10**9 + 7)
