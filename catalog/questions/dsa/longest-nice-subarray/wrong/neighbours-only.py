def longest_nice_subarray(nums):
    # Wrong on purpose: only compares each value with the one just before it, never with the rest of the window.
    best = 0
    start = 0
    for i in range(len(nums)):
        if i > 0 and nums[i] & nums[i - 1]:
            start = i
        best = max(best, i - start + 1)
    return best
