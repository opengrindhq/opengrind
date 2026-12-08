def missing_number(nums):
    nums = sorted(nums)
    for i, v in enumerate(nums):
        if v != i:
            return i
    return len(nums)
