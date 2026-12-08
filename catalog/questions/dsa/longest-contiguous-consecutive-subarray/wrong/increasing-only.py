def longest_consecutive_subarray(arr):
    # Wrong on purpose: only counts stretches that rise by exactly one at each step.
    if not arr:
        return 0
    best = 1
    run = 1
    for i in range(1, len(arr)):
        if arr[i] == arr[i - 1] + 1:
            run += 1
        else:
            run = 1
        best = max(best, run)
    return best
