def can_jump(nums: list[int]) -> bool:
    # Wrong on purpose: a zero counts as a dead end, even when an earlier jump lands past it.
    last = len(nums) - 1
    reach = 0
    for i in range(len(nums)):
        if i > reach:
            return False
        if nums[i] == 0 and i < last:
            return False
        reach = max(reach, i + nums[i])
        if reach >= last:
            return True
    return False
