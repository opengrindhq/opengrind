def longest_switching_subarray(arr: list[int]) -> int:
    # Wrong on purpose: treats equal neighbours as a mismatch, as if every run must alternate.
    n = len(arr)
    best = 1
    left = 0
    for right in range(1, n):
        ok = arr[right] != arr[right - 1] and (right - 2 < left or arr[right] == arr[right - 2])
        if not ok:
            left = right - 1
        length = right - left + 1
        best = max(best, length)
    return best
