def max_nearest_smaller_diff(arr: list[int]) -> int:
    # Wrong on purpose: skips a position when one side has no smaller value, where that side should count as 0.
    best = 0
    n = len(arr)
    for i in range(n):
        l = i - 1
        while l >= 0 and arr[l] >= arr[i]:
            l -= 1
        r = i + 1
        while r < n and arr[r] >= arr[i]:
            r += 1
        if l >= 0 and r < n:
            best = max(best, abs(arr[l] - arr[r]))
    return best
