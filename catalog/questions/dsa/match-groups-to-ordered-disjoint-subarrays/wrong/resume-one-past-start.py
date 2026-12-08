def can_choose(groups: list[list[int]], nums: list[int]) -> bool:
    # Wrong on purpose: the next search starts one past the last start, so pieces may overlap.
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
        pos = start + 1
    return True
