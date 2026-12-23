def jump(nums: list[int]) -> int:
    # Wrong on purpose: the scan also visits the last cell, so a block ending there costs one jump too many.
    jumps = 0
    end = 0
    reach = 0
    for i in range(len(nums)):
        far = i + nums[i]
        reach = max(reach, far)
        if i == end:
            jumps += 1
            end = reach
    return jumps
