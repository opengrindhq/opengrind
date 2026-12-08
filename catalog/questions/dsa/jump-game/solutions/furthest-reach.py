def can_jump(nums: list[int]) -> bool:
    last = len(nums) - 1
    reach = 0
    for i in range(len(nums)):
        if i > reach:
            return False
        reach = max(reach, i + nums[i])
        if reach >= last:
            return True
    return False
