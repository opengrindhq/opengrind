def line_max(houses: list[int]) -> int:
    take, skip = 0, 0
    for money in houses:
        take, skip = skip + money, max(skip, take)
    return max(take, skip)


def rob(nums: list[int]) -> int:
    if len(nums) == 1:
        return nums[0]
    return max(line_max(nums[1:]), line_max(nums[:-1]))
