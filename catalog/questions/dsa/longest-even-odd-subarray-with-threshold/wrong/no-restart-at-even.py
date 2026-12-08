def longest_alternating_subarray(nums, threshold):
    best = 0
    run = 0
    for i, x in enumerate(nums):
        if x > threshold:
            run = 0
        elif run > 0 and x % 2 != nums[i - 1] % 2:
            run += 1
        elif run == 0 and x % 2 == 0:
            run = 1
        else:
            run = 0
        best = max(best, run)
    return best
