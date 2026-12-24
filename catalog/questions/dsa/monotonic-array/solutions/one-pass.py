def is_monotonic(nums: list[int]) -> bool:
    rose = fell = False
    for i in range(1, len(nums)):
        prev, cur = nums[i - 1], nums[i]
        if cur > prev:
            rose = True
        elif cur < prev:
            fell = True
        if rose and fell:
            return False
    return True
