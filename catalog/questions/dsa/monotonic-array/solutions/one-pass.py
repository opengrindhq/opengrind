def is_monotonic(nums: list[int]) -> bool:
    rose = fell = False
    for prev, cur in zip(nums, nums[1:]):
        if cur > prev:
            rose = True
        elif cur < prev:
            fell = True
        if rose and fell:
            return False
    return True
