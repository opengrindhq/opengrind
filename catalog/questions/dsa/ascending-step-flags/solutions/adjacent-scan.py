def ascending_flags(nums: list[int]) -> list[int]:
    flags = [1]
    for i in range(1, len(nums)):
        flags.append(1 if nums[i] > nums[i - 1] else 0)
    return flags
