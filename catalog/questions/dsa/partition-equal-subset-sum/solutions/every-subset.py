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
        return pick(i + 1, so_far + nums[i]) or pick(i + 1, so_far)

    return pick(0, 0)
