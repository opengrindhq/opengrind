def can_jump(nums: list[int]) -> bool:
    # Wrong on purpose: places that can't be reached still extend the reach.
    last = len(nums) - 1
    reach = 0
    for i in range(len(nums)):
        reach = max(reach, i + nums[i])
        if reach >= last:
            return True
    return False
