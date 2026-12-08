def check(nums: list[int]) -> bool:
    # Wrong on purpose: allows one drop, but never compares the pair that wraps around.
    drops = 0
    for i in range(len(nums) - 1):
        if nums[i] > nums[i + 1]:
            drops += 1
    return drops <= 1
