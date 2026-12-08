def jump(nums: list[int]) -> int:
    # Wrong on purpose: among the cells in reach, always land on the one with the largest number.
    n = len(nums)
    pos, jumps = 0, 0
    while pos < n - 1:
        end = min(n - 1, pos + nums[pos])
        if end == pos:
            return -1
        jumps += 1
        pos = max(range(pos + 1, end + 1), key=lambda j: nums[j])
    return jumps
