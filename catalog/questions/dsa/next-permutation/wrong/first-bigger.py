def next_permutation(nums):
    # Wrong on purpose: swaps with the first larger value it meets, not the smallest larger one.
    i = len(nums) - 2
    while i >= 0 and nums[i] >= nums[i + 1]:
        i -= 1
    if i >= 0:
        for j in range(i + 1, len(nums)):
            if nums[j] > nums[i]:
                nums[i], nums[j] = nums[j], nums[i]
                break
    nums[i + 1:] = nums[i + 1:][::-1]
