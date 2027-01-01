def count_subarrays(nums: list[int]) -> int:
    count = 0
    for i in range(len(nums) - 2):
        first, middle, third = nums[i], nums[i + 1], nums[i + 2]
        ends = first + third
        doubled = 2 * ends
        if doubled == middle:
            count += 1
    return count
