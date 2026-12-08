def longest_alternating_subarray(nums, threshold):
    best = 0
    n = len(nums)
    for l in range(n):
        if nums[l] % 2 != 0 or nums[l] > threshold:
            continue
        length = 1
        for r in range(l + 1, n):
            if nums[r] > threshold or nums[r] % 2 == nums[r - 1] % 2:
                break
            length += 1
        best = max(best, length)
    return best
