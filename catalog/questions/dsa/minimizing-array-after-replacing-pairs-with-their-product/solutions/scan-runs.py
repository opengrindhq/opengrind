def min_array_length(nums: list[int], k: int) -> int:
    # Zero times anything is zero, so a zero lets the whole array merge into one value.
    if 0 in nums:
        return 1
    groups = 1
    product = nums[0]
    for x in nums[1:]:
        if product * x <= k:
            product *= x
        else:
            groups += 1
            product = x
    return groups
