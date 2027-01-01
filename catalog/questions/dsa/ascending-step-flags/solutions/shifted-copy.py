def ascending_flags(nums: list[int]) -> list[int]:
    # shifted[i] is the element before nums[i]. Its first value is only a filler.
    shifted = nums[:1] + nums[:-1]
    flags = [1]
    for i in range(1, len(nums)):
        before = shifted[i]
        flag = 1 if nums[i] > before else 0
        flags.append(flag)
    return flags
