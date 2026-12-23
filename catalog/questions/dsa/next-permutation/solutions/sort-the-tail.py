def next_permutation(nums):
    last = len(nums) - 1
    tail = last  # everything from tail on never rises: its largest order
    i = tail - 1
    while i >= 0 and nums[i] >= nums[tail]:
        tail = i
        i -= 1
    if i >= 0:
        j = last
        while nums[j] <= nums[i]:
            j -= 1
        nums[i], nums[j] = nums[j], nums[i]
    nums[tail:] = sorted(nums[tail:])
