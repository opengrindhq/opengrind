def max_score(nums: list[int]) -> int:
    total = sum(nums)
    if len(nums) % 2 == 1:
        return total - min(nums)
    return total - min(nums[i] + nums[i + 1] for i in range(len(nums) - 1))
