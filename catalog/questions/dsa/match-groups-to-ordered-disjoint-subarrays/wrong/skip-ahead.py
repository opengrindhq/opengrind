def can_choose(groups: list[list[int]], nums: list[int]) -> bool:
    # Wrong on purpose: after a partial match it jumps to the value that differed, over starts that may fit.
    pos = 0
    for group in groups:
        size = len(group)
        start = -1
        s = pos
        while s + size <= len(nums):
            matched = 0
            while matched < size and nums[s + matched] == group[matched]:
                matched += 1
            if matched == size:
                start = s
                break
            s += max(matched, 1)
        if start < 0:
            return False
        pos = start + size
    return True
