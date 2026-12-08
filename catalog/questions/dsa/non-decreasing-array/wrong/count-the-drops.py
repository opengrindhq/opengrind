def check_possibility(nums: list[int]) -> bool:
    # Wrong on purpose: counts the drops and never checks that the one drop can be repaired.
    drops = sum(1 for i in range(len(nums) - 1) if nums[i] > nums[i + 1])
    return drops <= 1
