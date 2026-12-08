def can_choose(groups: list[list[int]], nums: list[int]) -> bool:
    pos = 0
    for group in groups:
        size = len(group)
        start = -1
        for s in range(pos, len(nums) - size + 1):
            if nums[s:s + size] == group:
                start = s
                break
        if start < 0:
            return False
        pos = start + size
    return True
