def count_smaller(nums: list[int]) -> list[int]:
    # Wrong on purpose: counts the smaller values before each position instead of after it.
    return [sum(1 for j in range(i) if nums[j] < nums[i]) for i in range(len(nums))]
