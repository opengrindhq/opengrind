def can_be_increasing(nums):
    for i in range(1, len(nums)):
        if nums[i - 1] >= nums[i]:
            return strictly_increasing_without(nums, i - 1) or strictly_increasing_without(nums, i)
    return True


def strictly_increasing_without(nums, skip):
    prev = None
    for i, v in enumerate(nums):
        if i == skip:
            continue
        if prev is not None and prev >= v:
            return False
        prev = v
    return True
