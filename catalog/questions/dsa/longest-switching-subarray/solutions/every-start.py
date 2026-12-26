def longest_switching_subarray(arr: list[int]) -> int:
    n = len(arr)
    best = 0
    for start in range(n):
        end = start
        while end + 1 < n and (end + 1 - start < 2 or arr[end + 1] == arr[end - 1]):
            end += 1
        length = end - start + 1
        best = max(best, length)
    return best
