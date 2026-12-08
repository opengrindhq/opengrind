def intersection(nums: list[list[int]]) -> list[int]:
    # Wrong on purpose: only the first two lists are compared, so later lists never drop a value.
    if len(nums) == 1:
        return sorted(nums[0])
    return sorted(set(nums[0]) & set(nums[1]))
