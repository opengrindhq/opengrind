def find_pivot(nums: list[int]) -> int:
    n = len(nums)
    for i, x in enumerate(nums):
        left_max = -1  # an empty left side passes, since every value is at least 0
        for j in range(i):
            left_max = max(left_max, nums[j])
        right_min = float('inf')  # an empty right side passes
        for j in range(i + 1, n):
            right_min = min(right_min, nums[j])
        if left_max < x < right_min:
            return x
    return -1
