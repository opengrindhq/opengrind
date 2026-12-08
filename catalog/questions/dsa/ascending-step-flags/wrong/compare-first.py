def ascending_flags(nums: list[int]) -> list[int]:
    # Wrong on purpose: every element is compared with the first one, not the one before it.
    flags = [1]
    for i in range(1, len(nums)):
        flags.append(1 if nums[i] > nums[0] else 0)
    return flags
