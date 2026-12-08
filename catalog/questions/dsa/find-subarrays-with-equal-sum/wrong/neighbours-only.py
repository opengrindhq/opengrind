def find_subarrays(nums):
    # Wrong on purpose: compares each pair sum only with the one directly after it.
    sums = [nums[i] + nums[i + 1] for i in range(len(nums) - 1)]
    return any(sums[i] == sums[i + 1] for i in range(len(sums) - 1))
