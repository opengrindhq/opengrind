def min_array_length(nums: list[int], k: int) -> int:
    # Wrong on purpose: the same scan, but a zero is treated like any other element.
    groups = 1
    product = nums[0]
    for x in nums[1:]:
        if product * x <= k:
            product *= x
        else:
            groups += 1
            product = x
    return groups
