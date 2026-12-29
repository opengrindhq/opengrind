def min_array_length(nums: list[int], k: int) -> int:
    # Zero times anything is zero, so a zero can take in the whole array.
    if 0 in nums:
        return 1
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
