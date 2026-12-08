def valid_partition(nums):
    # Wrong on purpose: takes a triple whenever one is found, and never goes back.
    i, n = 0, len(nums)
    while i < n:
        if i + 3 <= n and (nums[i] == nums[i + 1] == nums[i + 2] or (nums[i + 1] == nums[i] + 1 and nums[i + 2] == nums[i + 1] + 1)):
            i += 3
        elif i + 2 <= n and nums[i] == nums[i + 1]:
            i += 2
        else:
            return False
    return True
