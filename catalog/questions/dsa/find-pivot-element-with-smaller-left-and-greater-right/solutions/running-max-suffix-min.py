def find_pivot(nums: list[int]) -> int:
    n = len(nums)
    # Smallest value at or after each index. The extra slot at n stands for an empty right side.
    suffix_min = [float('inf')] * (n + 1)
    for j in range(n - 1, -1, -1):
        suffix_min[j] = min(nums[j], suffix_min[j + 1])
    left_max = -1  # an empty left side passes, since every value is at least 0
    for i, x in enumerate(nums):
        right_min = suffix_min[i + 1]
        if left_max < x < right_min:
            return x
        left_max = max(left_max, x)
    return -1
