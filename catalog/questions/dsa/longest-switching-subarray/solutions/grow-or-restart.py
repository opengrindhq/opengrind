def longest_switching_subarray(arr: list[int]) -> int:
    n = len(arr)
    best = 1
    left = 0
    for right in range(1, n):
        if not (right - 2 >= left and arr[right] == arr[right - 2]):
            left = right - 1
        length = right - left + 1
        best = max(best, length)
    return best
