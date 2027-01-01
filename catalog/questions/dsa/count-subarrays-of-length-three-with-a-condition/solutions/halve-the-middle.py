def count_subarrays(nums: list[int]) -> int:
    count = 0
    for i in range(len(nums) - 2):
        first, middle, third = nums[i], nums[i + 1], nums[i + 2]
        ends = first + third
        half = middle / 2  # the exact half: 3 gives 1.5, which no sum of integers equals
        if ends == half:
            count += 1
    return count
