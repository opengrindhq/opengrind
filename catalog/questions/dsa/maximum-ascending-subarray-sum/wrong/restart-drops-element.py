def max_ascending_sum(nums: list[int]) -> int:
    # Wrong on purpose: a restart sets the total to zero and forgets the value that broke the stretch.
    best = current = nums[0]
    for i in range(1, len(nums)):
        if nums[i] > nums[i - 1]:
            current += nums[i]
        else:
            current = 0
        best = max(best, current)
    return best
