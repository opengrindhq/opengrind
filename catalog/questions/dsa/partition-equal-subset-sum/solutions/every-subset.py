def can_partition(nums: list[int]) -> bool:
    total = sum(nums)
    if total % 2:
        return False
    half = total // 2

    def pick(i: int, so_far: int) -> bool:
        if so_far == half:
            return True
        if so_far > half or i == len(nums):
            return False
        # Put this number in the group, then try leaving it out (adding 0).
        for added in (nums[i], 0):
            if pick(i + 1, so_far + added):
                return True
        return False

    return pick(0, 0)
