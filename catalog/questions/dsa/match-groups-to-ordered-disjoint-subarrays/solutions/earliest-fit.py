def can_choose(groups: list[list[int]], nums: list[int]) -> bool:
    pos = 0  # the first index no piece has used or passed
    for g, group in enumerate(groups):
        size = len(group)
        start = -1
        for s in range(pos, len(nums) - size + 1):
            matched = 0
            while matched < size and nums[s + matched] == group[matched]:
                matched += 1
            if matched == size:
                start = s
                break
        if start < 0:
            return False
        pos = start + size  # the next group begins after this piece
    return True
