def reverse_array(nums: list[int]) -> list[int]:
    return [nums[i] for i in range(len(nums) - 1, -1, -1)]
