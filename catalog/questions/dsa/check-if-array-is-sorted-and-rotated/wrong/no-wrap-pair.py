def check(nums: list[int]) -> bool:
    # Wrong on purpose: the pair that wraps from the last value to the first is never compared.
    drops = 0
    for i in range(len(nums) - 1):
        if nums[i] > nums[i + 1]:
            drops += 1
    return drops == 0
