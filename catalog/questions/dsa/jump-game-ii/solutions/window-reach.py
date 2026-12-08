def jump(nums: list[int]) -> int:
    jumps = 0
    reach = 0  # furthest cell reachable with `jumps` jumps
    edge = 0   # furthest cell reachable with one more jump, from the cells scanned so far
    for i in range(len(nums) - 1):
        edge = max(edge, i + nums[i])
        if i == reach:
            jumps += 1
            reach = edge
    return jumps
