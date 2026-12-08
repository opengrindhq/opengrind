def number_of_arithmetic_slices(nums: list[int]) -> int:
    n = len(nums)
    count = 0
    for start in range(n):
        for end in range(start + 2, n):
            gap = nums[start + 1] - nums[start]
            if all(nums[k + 1] - nums[k] == gap for k in range(start, end)):
                count += 1
    return count
