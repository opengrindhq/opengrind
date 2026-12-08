def jump(nums: list[int]) -> int:
    # Wrong on purpose: the scan also visits the last cell, so a block ending there costs one jump too many.
    jumps = 0
    reach = 0
    edge = 0
    for i in range(len(nums)):
        edge = max(edge, i + nums[i])
        if i == reach:
            jumps += 1
            reach = edge
    return jumps
