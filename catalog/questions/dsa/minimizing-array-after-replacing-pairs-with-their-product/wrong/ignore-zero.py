def min_array_length(nums: list[int], k: int) -> int:
    # Wrong on purpose: the same scan, but a zero is treated like any other element.
    groups = 1
    start = 0  # where the current group begins
    product = nums[0]
    for i in range(1, len(nums)):
        joined = product * nums[i]
        if joined <= k:
            product = joined
        else:
            groups += 1
            start = i
            product = nums[i]
    return groups
