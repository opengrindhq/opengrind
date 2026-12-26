def longest_switching_subarray(arr: list[int]) -> int:
    # Wrong on purpose: after a mismatch, the new value starts a run of one.
    n = len(arr)
    if n <= 2:
        return n
    length = 2
    best = 2
    for right in range(2, n):
        if arr[right] == arr[right - 2]:
            length += 1
        else:
            length = 1
        best = max(best, length)
    return best
