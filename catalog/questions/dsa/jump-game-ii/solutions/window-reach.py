def jump(nums: list[int]) -> int:
    jumps = 0
    end = 0    # last cell of the block reached with `jumps` jumps
    reach = 0  # furthest cell one more jump can get to, from the cells scanned so far
    for i in range(len(nums) - 1):
        far = i + nums[i]  # where the longest jump from here lands
        reach = max(reach, far)
        if i == end:
            jumps += 1
            end = reach
    return jumps
