def max_sliding_window(nums, k):
    result = []
    for start in range(len(nums) - k + 1):
        end = start + k - 1
        best = start  # position of the largest number seen in this window
        for i in range(start + 1, end + 1):
            if nums[i] > nums[best]:
                best = i
        result.append(nums[best])
    return result
