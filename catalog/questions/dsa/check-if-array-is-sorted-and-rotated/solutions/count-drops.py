def check(nums: list[int]) -> bool:
    n = len(nums)
    drops = 0
    for i in range(n):
        # After the last value comes the first one: the list is read as a circle.
        j = (i + 1) % n
        value = nums[i]
        after = nums[j]
        if value > after:
            drops += 1
    return drops <= 1
