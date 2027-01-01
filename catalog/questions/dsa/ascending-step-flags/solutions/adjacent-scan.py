def ascending_flags(nums: list[int]) -> list[int]:
    flags = [1]
    for i in range(1, len(nums)):
        before = nums[i - 1]
        flag = 1 if nums[i] > before else 0
        flags.append(flag)
    return flags
