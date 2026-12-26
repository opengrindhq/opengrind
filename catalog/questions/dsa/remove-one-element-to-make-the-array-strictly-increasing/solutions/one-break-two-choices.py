def can_be_increasing(nums):
    for i in range(1, len(nums)):
        before, after = nums[i - 1], nums[i]
        if before >= after:
            return strictly_increasing_without(nums, i - 1) or strictly_increasing_without(nums, i)
    return True


def strictly_increasing_without(nums, skip):
    prev = None
    for j in range(len(nums)):
        if j == skip:
            continue
        value = nums[j]
        if prev is not None and prev >= value:
            return False
        prev = value
    return True
