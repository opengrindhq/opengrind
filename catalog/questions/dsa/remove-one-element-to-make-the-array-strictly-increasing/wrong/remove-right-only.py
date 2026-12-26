def can_be_increasing(nums):
    # Wrong on purpose: at the first break, only ever deletes the right-hand number.
    for i in range(1, len(nums)):
        before, after = nums[i - 1], nums[i]
        if before >= after:
            rest = nums[:i] + nums[i + 1:]
            return all(rest[j - 1] < rest[j] for j in range(1, len(rest)))
    return True
