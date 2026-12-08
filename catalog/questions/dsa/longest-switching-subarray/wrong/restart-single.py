def longest_switching_subarray(arr: list[int]) -> int:
    # Wrong on purpose: after a mismatch, the new value starts a run of one.
    n = len(arr)
    if n <= 2:
        return n
    cur = 2
    best = 2
    for right in range(2, n):
        if arr[right] == arr[right - 2]:
            cur += 1
        else:
            cur = 1
        best = max(best, cur)
    return best
