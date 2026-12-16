def can_jump(nums: list[int]) -> bool:
    last = len(nums) - 1
    reach = 0
    for i in range(len(nums)):
        if i > reach:
            return False
        far = i + nums[i]  # where the longest jump from here lands
        reach = max(reach, far)
        if reach >= last:
            return True
    return False
